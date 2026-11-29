using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using ChatOrtak;

namespace ChatSunucu.Ag;

/// <summary>
/// Sohbet sunucusunun ağ motoru. <see cref="TcpListener"/> ile bağlantıları kabul eder,
/// her istemciyi ayrı bir görevde dinler ve gelen mesajları tüm odaya yayınlar.
/// Arayüzden bağımsızdır; olaylar (event) aracılığıyla forma haber verir.
/// </summary>
public class SunucuMotoru
{
    private readonly ConcurrentDictionary<BagliIstemci, byte> _istemciler = new();
    private TcpListener? _dinleyici;
    private CancellationTokenSource? _iptal;

    /// <summary>Sunucu şu anda dinliyor mu?</summary>
    public bool Calisiyor { get; private set; }

    /// <summary>Dinlenen port.</summary>
    public int Port { get; private set; }

    /// <summary>Odaya katılmış istemci sayısı.</summary>
    public int IstemciSayisi => _istemciler.Keys.Count(i => i.OdayaKatildi);

    /// <summary>Günlüğe yazılacak bir olay oluştuğunda tetiklenir.</summary>
    public event EventHandler<string>? Gunluk;

    /// <summary>Bağlı istemci listesi değiştiğinde tetiklenir.</summary>
    public event EventHandler<IReadOnlyList<BagliIstemci>>? IstemcilerDegisti;

    /// <summary>Odada bir mesaj dolaştığında tetiklenir (arayüzde göstermek için).</summary>
    public event EventHandler<Mesaj>? MesajIsledi;

    /// <summary>Sunucunun durumu değiştiğinde (başladı / durdu) tetiklenir.</summary>
    public event EventHandler? DurumDegisti;

    /// <summary>
    /// Sunucuyu belirtilen portta başlatır.
    /// </summary>
    /// <exception cref="SocketException">Port kullanımdaysa veya açılamazsa.</exception>
    public void Baslat(int port)
    {
        if (Calisiyor)
        {
            return;
        }

        _dinleyici = new TcpListener(IPAddress.Any, port);
        _dinleyici.Start();

        Port = port;
        Calisiyor = true;
        _iptal = new CancellationTokenSource();

        GunlukYaz($"Sunucu başlatıldı. Port: {port}");
        DurumDegisti?.Invoke(this, EventArgs.Empty);

        // Kabul döngüsü arka planda çalışır; arayüz donmaz.
        _ = KabulDongusuAsync(_iptal.Token);
    }

    /// <summary>Sunucuyu durdurur ve tüm istemcileri düşürür.</summary>
    public async Task DurdurAsync()
    {
        if (!Calisiyor)
        {
            return;
        }

        Calisiyor = false;
        _iptal?.Cancel();

        var kapanis = new Mesaj(MesajTuru.Sistem, Protokol.SunucuAdi, "Sunucu kapatılıyor. Bağlantınız sonlandırıldı.");
        foreach (BagliIstemci istemci in _istemciler.Keys)
        {
            await istemci.GonderAsync(kapanis).ConfigureAwait(false);
            istemci.Dispose();
        }

        _istemciler.Clear();

        try
        {
            _dinleyici?.Stop();
        }
        catch (SocketException)
        {
            // Zaten kapanmış olabilir.
        }

        _dinleyici = null;
        _iptal?.Dispose();
        _iptal = null;

        GunlukYaz("Sunucu durduruldu.");
        IstemcilerDegisti?.Invoke(this, Array.Empty<BagliIstemci>());
        DurumDegisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Yeni bağlantıları kabul eden ana döngü.</summary>
    private async Task KabulDongusuAsync(CancellationToken iptal)
    {
        try
        {
            while (!iptal.IsCancellationRequested && _dinleyici is not null)
            {
                TcpClient soket = await _dinleyici.AcceptTcpClientAsync(iptal).ConfigureAwait(false);
                var istemci = new BagliIstemci(soket);
                _istemciler.TryAdd(istemci, 0);
                GunlukYaz($"Yeni bağlantı: {istemci.Adres}");

                // Her istemci kendi görevinde dinlenir.
                _ = IstemciyiDinleAsync(istemci, iptal);
            }
        }
        catch (OperationCanceledException)
        {
            // Sunucu durduruldu; beklenen durum.
        }
        catch (ObjectDisposedException)
        {
            // Dinleyici kapatıldı; beklenen durum.
        }
        catch (SocketException hata)
        {
            GunlukYaz($"Dinleme hatası: {hata.Message}");
        }
    }

    /// <summary>Tek bir istemciden gelen satırları okuyup işler.</summary>
    private async Task IstemciyiDinleAsync(BagliIstemci istemci, CancellationToken iptal)
    {
        try
        {
            while (!iptal.IsCancellationRequested)
            {
                string? satir = await istemci.SatirOkuAsync(iptal).ConfigureAwait(false);
                if (satir is null)
                {
                    break;
                }

                if (!Mesaj.Coz(satir, out Mesaj? mesaj) || mesaj is null)
                {
                    GunlukYaz($"Çözümlenemeyen mesaj ({istemci.Adres}) yok sayıldı.");
                    continue;
                }

                await MesajiIsleAsync(istemci, mesaj).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // Sunucu kapanıyor.
        }
        catch (IOException)
        {
            // Bağlantı beklenmedik şekilde koptu.
        }
        catch (ObjectDisposedException)
        {
            // İstemci kendi isteğiyle ayrıldığı için akış zaten kapatılmış.
        }
        catch (InvalidOperationException)
        {
            // Okuyucu kapatılmışken okuma denendi; bağlantı sonlanmış demektir.
        }
        catch (Exception hata)
        {
            GunlukYaz($"İstemci hatası ({istemci.Adres}): {hata.Message}");
        }
        finally
        {
            await IstemciyiCikarAsync(istemci).ConfigureAwait(false);
        }
    }

    /// <summary>Gelen mesajı türüne göre işler.</summary>
    private async Task MesajiIsleAsync(BagliIstemci istemci, Mesaj mesaj)
    {
        switch (mesaj.Tur)
        {
            case MesajTuru.Katilim:
                await KatilimiIsleAsync(istemci, mesaj).ConfigureAwait(false);
                break;

            case MesajTuru.Metin when istemci.OdayaKatildi:
                MesajIsledi?.Invoke(this, mesaj);
                await HerkeseYayinlaAsync(new Mesaj(MesajTuru.Metin, istemci.KullaniciAdi, mesaj.Metin)).ConfigureAwait(false);
                break;

            case MesajTuru.Ozel when istemci.OdayaKatildi:
                await OzelMesajiIsleAsync(istemci, mesaj).ConfigureAwait(false);
                break;

            case MesajTuru.Ayrilma:
                await IstemciyiCikarAsync(istemci).ConfigureAwait(false);
                break;

            default:
                await istemci.GonderAsync(
                    new Mesaj(MesajTuru.Hata, Protokol.SunucuAdi, "Önce geçerli bir kullanıcı adıyla odaya katılmalısınız."))
                    .ConfigureAwait(false);
                break;
        }
    }

    /// <summary>Katılım isteğini doğrular; kullanıcı adı doluysa reddeder.</summary>
    private async Task KatilimiIsleAsync(BagliIstemci istemci, Mesaj mesaj)
    {
        string istenenAd = mesaj.Kullanici.Trim();

        if (!Protokol.KullaniciAdiGecerliMi(istenenAd, out string hataMetni))
        {
            await istemci.GonderAsync(new Mesaj(MesajTuru.Hata, Protokol.SunucuAdi, hataMetni)).ConfigureAwait(false);
            GunlukYaz($"Geçersiz kullanıcı adı reddedildi ({istemci.Adres}): {hataMetni}");
            return;
        }

        bool doluMu = _istemciler.Keys.Any(i =>
            i.OdayaKatildi && string.Equals(i.KullaniciAdi, istenenAd, StringComparison.OrdinalIgnoreCase));

        if (doluMu)
        {
            await istemci.GonderAsync(new Mesaj(
                MesajTuru.Hata,
                Protokol.SunucuAdi,
                $"'{istenenAd}' kullanıcı adı şu anda kullanılıyor. Lütfen başka bir ad deneyin."))
                .ConfigureAwait(false);
            GunlukYaz($"Kullanıcı adı çakışması reddedildi: {istenenAd} ({istemci.Adres})");
            return;
        }

        istemci.KullaniciAdi = istenenAd;
        istemci.OdayaKatildi = true;

        GunlukYaz($"{istenenAd} odaya katıldı ({istemci.Adres}).");

        await istemci.GonderAsync(new Mesaj(
            MesajTuru.Sistem,
            Protokol.SunucuAdi,
            $"Odaya hoş geldiniz, {istenenAd}. Özel mesaj için: {Protokol.OzelKomut} kullanici mesaj"))
            .ConfigureAwait(false);

        await HerkeseYayinlaAsync(new Mesaj(MesajTuru.Katilim, istenenAd, string.Empty), istemci).ConfigureAwait(false);
        await KullaniciListesiniYayinlaAsync().ConfigureAwait(false);
        IstemcilerDegisti?.Invoke(this, _istemciler.Keys.ToList());
    }

    /// <summary>Özel mesajı yalnızca hedef kullanıcıya ve gönderene iletir.</summary>
    private async Task OzelMesajiIsleAsync(BagliIstemci gonderen, Mesaj mesaj)
    {
        BagliIstemci? hedef = _istemciler.Keys.FirstOrDefault(i =>
            i.OdayaKatildi && string.Equals(i.KullaniciAdi, mesaj.Hedef, StringComparison.OrdinalIgnoreCase));

        if (hedef is null)
        {
            await gonderen.GonderAsync(new Mesaj(
                MesajTuru.Hata,
                Protokol.SunucuAdi,
                $"'{mesaj.Hedef}' adlı kullanıcı odada bulunamadı."))
                .ConfigureAwait(false);
            return;
        }

        var ozel = new Mesaj(MesajTuru.Ozel, gonderen.KullaniciAdi, mesaj.Metin, hedef.KullaniciAdi);
        MesajIsledi?.Invoke(this, ozel);

        await hedef.GonderAsync(ozel).ConfigureAwait(false);
        if (hedef != gonderen)
        {
            await gonderen.GonderAsync(ozel).ConfigureAwait(false);
        }

        GunlukYaz($"Özel mesaj: {gonderen.KullaniciAdi} -> {hedef.KullaniciAdi}");
    }

    /// <summary>Mesajı odadaki tüm istemcilere gönderir.</summary>
    private async Task HerkeseYayinlaAsync(Mesaj mesaj, BagliIstemci? haric = null)
    {
        foreach (BagliIstemci istemci in _istemciler.Keys)
        {
            if (!istemci.OdayaKatildi || istemci == haric)
            {
                continue;
            }

            await istemci.GonderAsync(mesaj).ConfigureAwait(false);
        }
    }

    /// <summary>Güncel kullanıcı listesini tüm istemcilere gönderir.</summary>
    private async Task KullaniciListesiniYayinlaAsync()
    {
        string liste = Protokol.KullanicilariBirlestir(
            _istemciler.Keys.Where(i => i.OdayaKatildi).Select(i => i.KullaniciAdi).OrderBy(a => a));

        await HerkeseYayinlaAsync(new Mesaj(MesajTuru.KullaniciListesi, Protokol.SunucuAdi, liste)).ConfigureAwait(false);
    }

    /// <summary>İstemciyi listeden çıkarır, odaya ayrılma bildirimi yayınlar.</summary>
    private async Task IstemciyiCikarAsync(BagliIstemci istemci)
    {
        if (!_istemciler.TryRemove(istemci, out _))
        {
            return;
        }

        bool katilmisti = istemci.OdayaKatildi;
        string ad = istemci.KullaniciAdi;
        istemci.Dispose();

        if (katilmisti)
        {
            GunlukYaz($"{ad} odadan ayrıldı.");
            await HerkeseYayinlaAsync(new Mesaj(MesajTuru.Ayrilma, ad, string.Empty)).ConfigureAwait(false);
            await KullaniciListesiniYayinlaAsync().ConfigureAwait(false);
        }
        else
        {
            GunlukYaz($"Bağlantı kapandı: {istemci.Adres}");
        }

        IstemcilerDegisti?.Invoke(this, _istemciler.Keys.ToList());
    }

    /// <summary>Sunucu penceresinden bir duyuru yayınlar.</summary>
    public async Task DuyuruYapAsync(string metin)
    {
        if (!Calisiyor || string.IsNullOrWhiteSpace(metin))
        {
            return;
        }

        var duyuru = new Mesaj(MesajTuru.Sistem, Protokol.SunucuAdi, metin);
        MesajIsledi?.Invoke(this, duyuru);
        await HerkeseYayinlaAsync(duyuru).ConfigureAwait(false);
    }

    private void GunlukYaz(string metin)
    {
        Gunluk?.Invoke(this, $"[{DateTime.Now:HH:mm:ss}] {metin}");
    }
}
