namespace ChatOrtak;

/// <summary>Sunucu ile istemci arasında taşınan mesajın türü.</summary>
public enum MesajTuru
{
    /// <summary>İstemcinin odaya katılma isteği (ilk gönderilen mesaj).</summary>
    Katilim,

    /// <summary>İstemcinin odadan ayrılma bildirimi.</summary>
    Ayrilma,

    /// <summary>Herkese açık sohbet mesajı.</summary>
    Metin,

    /// <summary>Belirli bir kullanıcıya gönderilen özel mesaj.</summary>
    Ozel,

    /// <summary>Sunucunun ürettiği bilgi mesajı (giriş/çıkış bildirimi gibi).</summary>
    Sistem,

    /// <summary>Sunucunun ürettiği hata mesajı (ör. kullanıcı adı dolu).</summary>
    Hata,

    /// <summary>Odadaki kullanıcı listesinin güncellenmesi.</summary>
    KullaniciListesi
}
