using System.Text;

namespace ChatOrtak;

/// <summary>
/// Sunucu ve istemcinin ortak kullandığı sabitler ve yardımcı metotlar.
/// </summary>
public static class Protokol
{
    /// <summary>Uygulamanın varsayılan dinleme portu.</summary>
    public const int VarsayilanPort = 5000;

    /// <summary>Sistem mesajlarında kullanılan gönderen adı.</summary>
    public const string SunucuAdi = "SUNUCU";

    /// <summary>Kullanıcı listesi mesajında adları ayıran karakter.</summary>
    public const char KullaniciAyiraci = ';';

    /// <summary>Özel mesaj komutu.</summary>
    public const string OzelKomut = "/ozel";

    /// <summary>Kullanıcı adının en az ve en çok uzunluğu.</summary>
    public const int EnKisaKullaniciAdi = 2;

    /// <summary>Kullanıcı adının en çok uzunluğu.</summary>
    public const int EnUzunKullaniciAdi = 20;

    /// <summary>Ağ iletişiminde kullanılan kodlama.</summary>
    public static Encoding Kodlama => new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    /// <summary>
    /// Kullanıcı adının geçerli olup olmadığını denetler.
    /// </summary>
    /// <param name="ad">Denetlenecek ad.</param>
    /// <param name="hata">Geçersizse kullanıcıya gösterilecek açıklama.</param>
    public static bool KullaniciAdiGecerliMi(string? ad, out string hata)
    {
        hata = string.Empty;

        if (string.IsNullOrWhiteSpace(ad))
        {
            hata = "Kullanıcı adı boş olamaz.";
            return false;
        }

        string temiz = ad.Trim();
        if (temiz.Length < EnKisaKullaniciAdi || temiz.Length > EnUzunKullaniciAdi)
        {
            hata = $"Kullanıcı adı {EnKisaKullaniciAdi}-{EnUzunKullaniciAdi} karakter arasında olmalıdır.";
            return false;
        }

        if (temiz.Contains(Mesaj.Ayirac) || temiz.Contains(KullaniciAyiraci))
        {
            hata = $"Kullanıcı adı '{Mesaj.Ayirac}' veya '{KullaniciAyiraci}' karakteri içeremez.";
            return false;
        }

        return true;
    }

    /// <summary>
    /// "/ozel kullanici mesaj" biçimindeki komutu parçalarına ayırır.
    /// </summary>
    /// <returns>Komut doğru biçimdeyse true.</returns>
    public static bool OzelKomutuCoz(string girdi, out string hedef, out string metin)
    {
        hedef = string.Empty;
        metin = string.Empty;

        if (string.IsNullOrWhiteSpace(girdi))
        {
            return false;
        }

        string[] parcalar = girdi.Trim().Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
        if (parcalar.Length < 3 || !parcalar[0].Equals(OzelKomut, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        hedef = parcalar[1];
        metin = parcalar[2];
        return true;
    }

    /// <summary>Kullanıcı listesini tek bir metne dönüştürür.</summary>
    public static string KullanicilariBirlestir(IEnumerable<string> kullanicilar)
    {
        return string.Join(KullaniciAyiraci, kullanicilar);
    }

    /// <summary>Birleştirilmiş kullanıcı listesini diziye çevirir.</summary>
    public static string[] KullanicilariAyir(string birlesik)
    {
        return string.IsNullOrWhiteSpace(birlesik)
            ? Array.Empty<string>()
            : birlesik.Split(KullaniciAyiraci, StringSplitOptions.RemoveEmptyEntries);
    }
}
