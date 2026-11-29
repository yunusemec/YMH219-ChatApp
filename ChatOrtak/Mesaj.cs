using System.Globalization;

namespace ChatOrtak;

/// <summary>
/// Sunucu ile istemci arasında taşınan mesaj.
/// Ağ üzerinde tek satırlık <c>TUR|KULLANICI|ZAMAN|HEDEF|METIN</c> biçiminde gider.
/// </summary>
public class Mesaj
{
    /// <summary>Alanları ayıran karakter.</summary>
    public const char Ayirac = '|';

    /// <summary>Mesajın türü.</summary>
    public MesajTuru Tur { get; }

    /// <summary>Mesajı gönderen kullanıcının adı. Sistem mesajlarında "SUNUCU" kullanılır.</summary>
    public string Kullanici { get; }

    /// <summary>Mesajın oluşturulma zamanı.</summary>
    public DateTime Zaman { get; }

    /// <summary>Özel mesajlarda alıcının kullanıcı adı; diğer türlerde boş.</summary>
    public string Hedef { get; }

    /// <summary>Mesajın metni.</summary>
    public string Metin { get; }

    /// <summary>Zamanın HH:mm:ss biçimindeki gösterimi.</summary>
    public string ZamanMetni => Zaman.ToString("HH:mm:ss", CultureInfo.InvariantCulture);

    /// <summary>Yeni bir mesaj oluşturur.</summary>
    public Mesaj(MesajTuru tur, string kullanici, string metin, string hedef = "", DateTime? zaman = null)
    {
        Tur = tur;
        Kullanici = kullanici ?? string.Empty;
        Metin = metin ?? string.Empty;
        Hedef = hedef ?? string.Empty;
        Zaman = zaman ?? DateTime.Now;
    }

    /// <summary>Mesajı ağ üzerinden gönderilecek tek satırlık metne çevirir.</summary>
    public string Kodla()
    {
        return string.Join(
            Ayirac,
            Tur.ToString(),
            Kacir(Kullanici),
            Zaman.ToString("O", CultureInfo.InvariantCulture),
            Kacir(Hedef),
            Kacir(Metin));
    }

    /// <summary>
    /// Ağdan gelen satırı mesaja çevirir.
    /// </summary>
    /// <returns>Satır çözülebildiyse true.</returns>
    public static bool Coz(string? satir, out Mesaj? mesaj)
    {
        mesaj = null;
        if (string.IsNullOrWhiteSpace(satir))
        {
            return false;
        }

        string[] parcalar = satir.Split(Ayirac);
        if (parcalar.Length < 5)
        {
            return false;
        }

        if (!Enum.TryParse(parcalar[0], ignoreCase: true, out MesajTuru tur))
        {
            return false;
        }

        DateTime zaman = DateTime.TryParse(
            parcalar[2],
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind,
            out DateTime cozulen)
            ? cozulen
            : DateTime.Now;

        mesaj = new Mesaj(tur, Geri(parcalar[1]), Geri(parcalar[4]), Geri(parcalar[3]), zaman);
        return true;
    }

    /// <summary>Ayıraç ve satır sonu karakterlerini güvenli hâle getirir.</summary>
    private static string Kacir(string deger)
    {
        return deger
            .Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("|", "&cizgi;", StringComparison.Ordinal)
            .Replace("\r", "&cr;", StringComparison.Ordinal)
            .Replace("\n", "&lf;", StringComparison.Ordinal);
    }

    /// <summary>Kaçırılmış karakterleri geri çevirir.</summary>
    private static string Geri(string deger)
    {
        return deger
            .Replace("&lf;", "\n", StringComparison.Ordinal)
            .Replace("&cr;", "\r", StringComparison.Ordinal)
            .Replace("&cizgi;", "|", StringComparison.Ordinal)
            .Replace("&amp;", "&", StringComparison.Ordinal);
    }

    /// <summary>Mesajı arayüzde gösterilecek okunabilir metne çevirir.</summary>
    public override string ToString()
    {
        return Tur switch
        {
            MesajTuru.Sistem => $"[{ZamanMetni}] * {Metin}",
            MesajTuru.Hata => $"[{ZamanMetni}] ! {Metin}",
            MesajTuru.Ozel => $"[{ZamanMetni}] (özel) {Kullanici} -> {Hedef}: {Metin}",
            MesajTuru.Katilim => $"[{ZamanMetni}] * {Kullanici} odaya katıldı.",
            MesajTuru.Ayrilma => $"[{ZamanMetni}] * {Kullanici} odadan ayrıldı.",
            _ => $"[{ZamanMetni}] {Kullanici}: {Metin}"
        };
    }
}
