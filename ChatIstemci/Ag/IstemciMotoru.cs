using System.Net.Sockets;
using ChatOrtak;

namespace ChatIstemci.Ag;

/// <summary>
/// İstemcinin ağ motoru. Sunucuya <see cref="TcpClient"/> ile bağlanır,
/// gelen satırları arka planda okur ve olaylarla arayüze bildirir.
/// </summary>
public class IstemciMotoru : IDisposable
{
    private TcpClient? _soket;
    private StreamReader? _okuyucu;
    private StreamWriter? _yazici;
    private CancellationTokenSource? _iptal;
    private bool _atildi;

    /// <summary>Sunucuya bağlı mı?</summary>
    public bool Bagli { get; private set; }

    /// <summary>Bu istemcinin kullanıcı adı.</summary>
    public string KullaniciAdi { get; private set; } = string.Empty;

    /// <summary>Bağlanılan sunucunun adresi.</summary>
    public string SunucuAdresi { get; private set; } = string.Empty;

    /// <summary>Sunucudan bir mesaj geldiğinde tetiklenir.</summary>
    public event EventHandler<Mesaj>? MesajAlindi;

    /// <summary>Bağlantı kesildiğinde tetiklenir. Parametre açıklama metnidir.</summary>
    public event EventHandler<string>? BaglantiKesildi;

    /// <summary>Bağlantı durumu değiştiğinde tetiklenir.</summary>
    public event EventHandler? DurumDegisti;

    /// <summary>
    /// Sunucuya bağlanır ve katılım mesajını gönderir.
    /// </summary>
    /// <param name="adres">Sunucu IP adresi veya makine adı.</param>
    /// <param name="port">Sunucu portu.</param>
    /// <param name="kullaniciAdi">Odada görünecek ad.</param>
    /// <exception cref="SocketException">Sunucuya ulaşılamazsa.</exception>
    public async Task BaglanAsync(string adres, int port, string kullaniciAdi)
    {
        if (Bagli)
        {
            return;
        }

        _soket = new TcpClient();

        // Sunucu kapalıysa kullanıcıyı uzun süre bekletmeyelim.
        using (var zamanAsimi = new CancellationTokenSource(TimeSpan.FromSeconds(8)))
        {
            await _soket.ConnectAsync(adres, port, zamanAsimi.Token).ConfigureAwait(false);
        }

        NetworkStream akis = _soket.GetStream();
        _okuyucu = new StreamReader(akis, Protokol.Kodlama);
        _yazici = new StreamWriter(akis, Protokol.Kodlama) { AutoFlush = true };

        KullaniciAdi = kullaniciAdi;
        SunucuAdresi = $"{adres}:{port}";
        Bagli = true;
        _iptal = new CancellationTokenSource();

        DurumDegisti?.Invoke(this, EventArgs.Empty);

        // Dinleme döngüsü arka planda başlar.
        _ = DinleAsync(_iptal.Token);

        await GonderAsync(new Mesaj(MesajTuru.Katilim, kullaniciAdi, string.Empty)).ConfigureAwait(false);
    }

    /// <summary>Sunucudan gelen satırları okuyup mesaja çevirir.</summary>
    private async Task DinleAsync(CancellationToken iptal)
    {
        string aciklama = "Bağlantı kapatıldı.";
        try
        {
            while (!iptal.IsCancellationRequested && _okuyucu is not null)
            {
                string? satir = await _okuyucu.ReadLineAsync(iptal).ConfigureAwait(false);
                if (satir is null)
                {
                    aciklama = "Sunucu bağlantıyı kapattı.";
                    break;
                }

                if (Mesaj.Coz(satir, out Mesaj? mesaj) && mesaj is not null)
                {
                    MesajAlindi?.Invoke(this, mesaj);
                }
            }
        }
        catch (OperationCanceledException)
        {
            aciklama = "Bağlantı kullanıcı tarafından kesildi.";
        }
        catch (IOException)
        {
            aciklama = "Sunucuyla bağlantı koptu.";
        }
        catch (ObjectDisposedException)
        {
            aciklama = "Bağlantı kapatıldı.";
        }
        finally
        {
            if (Bagli)
            {
                Temizle();
                BaglantiKesildi?.Invoke(this, aciklama);
                DurumDegisti?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>Herkese açık metin mesajı gönderir.</summary>
    public Task<bool> MetinGonderAsync(string metin)
    {
        return GonderAsync(new Mesaj(MesajTuru.Metin, KullaniciAdi, metin));
    }

    /// <summary>Belirli bir kullanıcıya özel mesaj gönderir.</summary>
    public Task<bool> OzelGonderAsync(string hedef, string metin)
    {
        return GonderAsync(new Mesaj(MesajTuru.Ozel, KullaniciAdi, metin, hedef));
    }

    /// <summary>Mesajı sunucuya yazar.</summary>
    private async Task<bool> GonderAsync(Mesaj mesaj)
    {
        if (!Bagli || _yazici is null)
        {
            return false;
        }

        try
        {
            await _yazici.WriteLineAsync(mesaj.Kodla()).ConfigureAwait(false);
            return true;
        }
        catch (IOException)
        {
            Temizle();
            BaglantiKesildi?.Invoke(this, "Mesaj gönderilemedi, bağlantı koptu.");
            DurumDegisti?.Invoke(this, EventArgs.Empty);
            return false;
        }
        catch (ObjectDisposedException)
        {
            return false;
        }
    }

    /// <summary>Sunucuya ayrılma bildirimi gönderip bağlantıyı kapatır.</summary>
    public async Task BaglantiyiKesAsync()
    {
        if (!Bagli)
        {
            return;
        }

        await GonderAsync(new Mesaj(MesajTuru.Ayrilma, KullaniciAdi, string.Empty)).ConfigureAwait(false);
        Temizle();
        BaglantiKesildi?.Invoke(this, "Bağlantı kapatıldı.");
        DurumDegisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Soket ve akışları kapatır.</summary>
    private void Temizle()
    {
        Bagli = false;

        try
        {
            _iptal?.Cancel();
            _okuyucu?.Dispose();
            _yazici?.Dispose();
            _soket?.Close();
        }
        catch (Exception)
        {
            // Kapatma sırasındaki hatalar yok sayılır.
        }

        _okuyucu = null;
        _yazici = null;
        _soket = null;
        _iptal?.Dispose();
        _iptal = null;
    }

    /// <summary>Kaynakları serbest bırakır.</summary>
    public void Dispose()
    {
        if (_atildi)
        {
            return;
        }

        _atildi = true;
        Temizle();
        GC.SuppressFinalize(this);
    }
}
