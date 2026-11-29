using System.Net;
using System.Net.Sockets;
using ChatOrtak;

namespace ChatSunucu.Ag;

/// <summary>
/// Sunucuya bağlı tek bir istemciyi temsil eder.
/// Soketi, okuma/yazma akışlarını ve kullanıcı bilgisini tutar.
/// </summary>
public class BagliIstemci : IDisposable
{
    private readonly TcpClient _soket;
    private readonly StreamReader _okuyucu;
    private readonly StreamWriter _yazici;
    private readonly SemaphoreSlim _yazmaKilidi = new(1, 1);
    private bool _atildi;

    /// <summary>İstemcinin kullanıcı adı. Katılım mesajı gelene kadar boştur.</summary>
    public string KullaniciAdi { get; set; } = string.Empty;

    /// <summary>İstemcinin uzak adresi (IP:port).</summary>
    public string Adres { get; }

    /// <summary>Bağlantının kurulduğu an.</summary>
    public DateTime BaglanmaZamani { get; } = DateTime.Now;

    /// <summary>İstemci odaya katıldı mı (geçerli kullanıcı adı verdi mi)?</summary>
    public bool OdayaKatildi { get; set; }

    /// <summary>Soket hâlâ bağlı mı?</summary>
    public bool Bagli => !_atildi && _soket.Connected;

    /// <summary>Verilen soket için yeni bir istemci sarmalayıcısı oluşturur.</summary>
    public BagliIstemci(TcpClient soket)
    {
        ArgumentNullException.ThrowIfNull(soket);

        _soket = soket;
        Adres = soket.Client.RemoteEndPoint is IPEndPoint uc
            ? $"{uc.Address}:{uc.Port}"
            : "bilinmiyor";

        NetworkStream akis = soket.GetStream();
        _okuyucu = new StreamReader(akis, Protokol.Kodlama);
        _yazici = new StreamWriter(akis, Protokol.Kodlama) { AutoFlush = true };
    }

    /// <summary>Karşı taraftan bir satır okur; bağlantı kapandıysa null döner.</summary>
    public async Task<string?> SatirOkuAsync(CancellationToken iptal)
    {
        return await _okuyucu.ReadLineAsync(iptal).ConfigureAwait(false);
    }

    /// <summary>
    /// İstemciye bir mesaj gönderir. Aynı anda birden fazla gönderim olabileceği
    /// için yazma işlemi semaphore ile korunur.
    /// </summary>
    /// <returns>Gönderim başarılıysa true.</returns>
    public async Task<bool> GonderAsync(Mesaj mesaj)
    {
        ArgumentNullException.ThrowIfNull(mesaj);

        if (!Bagli)
        {
            return false;
        }

        await _yazmaKilidi.WaitAsync().ConfigureAwait(false);
        try
        {
            await _yazici.WriteLineAsync(mesaj.Kodla()).ConfigureAwait(false);
            return true;
        }
        catch (IOException)
        {
            // Bağlantı koptu; çağıran taraf istemciyi listeden çıkaracak.
            return false;
        }
        catch (ObjectDisposedException)
        {
            return false;
        }
        finally
        {
            _yazmaKilidi.Release();
        }
    }

    /// <summary>Bağlantıyı kapatır ve kaynakları serbest bırakır.</summary>
    public void Dispose()
    {
        if (_atildi)
        {
            return;
        }

        _atildi = true;
        try
        {
            _okuyucu.Dispose();
            _yazici.Dispose();
            _soket.Close();
        }
        catch (Exception)
        {
            // Kapatma sırasındaki hatalar yok sayılır.
        }

        _yazmaKilidi.Dispose();
        GC.SuppressFinalize(this);
    }
}
