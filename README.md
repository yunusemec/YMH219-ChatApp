# YMH219 - TCP Sohbet Uygulaması (Sunucu + İstemci)

`TcpListener` / `TcpClient` üzerine kurulu, tamamen **async/await** çalışan bir
sohbet uygulaması. Tek bir solution altında üç proje bulunur: sunucu, istemci ve
ikisinin ortak kullandığı sınıf kütüphanesi.

Ders: YMH219 Nesne Tabanlı Programlama — soket programlama, asenkron programlama,
olaylar (event) ve farklı iş parçacığından arayüz güncelleme (`Invoke`).

## Projeler

| Proje | Tür | Görevi |
| --- | --- | --- |
| **ChatOrtak** | Sınıf kütüphanesi (`net8.0`) | Mesaj modeli ve protokol. Sunucu ve istemci bu projeye referans verir. |
| **ChatSunucu** | Windows Forms (`net8.0-windows`) | Bağlantıları kabul eder, mesajları odaya yayınlar, bağlı istemcileri listeler. |
| **ChatIstemci** | Windows Forms (`net8.0-windows`) | Sunucuya bağlanır, mesaj gönderir/alır. Aynı anda birden çok kopya çalıştırılabilir. |

## Kullanılan teknolojiler

| Teknoloji | Sürüm / Not |
| --- | --- |
| C# | 12 |
| .NET | 8.0 |
| Windows Forms | Sunucu ve istemci arayüzleri |
| `System.Net.Sockets` | `TcpListener`, `TcpClient` |
| `StreamReader` / `StreamWriter` | Satır bazlı, UTF-8 iletişim |
| `async` / `await`, `Task` | Tüm ağ işlemleri |
| NuGet paketi | **Yok** — yalnızca .NET temel kütüphaneleri |

## Kurulum ve çalıştırma

### `dotnet` komut satırı ile

```bash
git clone https://github.com/yunusemec/YMH219-ChatApp.git
cd YMH219-ChatApp
dotnet build
```

Sonra **üç ayrı terminalde**:

```bash
dotnet run --project ChatSunucu
```

```bash
dotnet run --project ChatIstemci
```

```bash
dotnet run --project ChatIstemci
```

### Visual Studio ile

1. `ChatApp.sln` dosyasını açın.
2. Çözüme sağ tıklayın → **Özellikler** → **Birden çok başlangıç projesi**:
   `ChatSunucu` ve `ChatIstemci` için **Başlat** seçin.
3. `F5` ile çalıştırın. İkinci istemci için `ChatIstemci.exe`'yi
   `bin\Debug\net8.0-windows` klasöründen bir kez daha açın.

### Kullanım sırası

1. Sunucuda portu seçin (varsayılan **5000**) ve **Sunucuyu Başlat**'a basın.
2. İstemcide IP (`127.0.0.1`), port ve bir **kullanıcı adı** girip **Bağlan**'a basın.
3. Mesajı yazıp `Enter`'a basın veya **Gönder**'e tıklayın.

> Aynı ağdaki başka bir bilgisayardan bağlanmak için sunucunun yerel IP adresini
> (`ipconfig`) kullanın ve Windows Güvenlik Duvarı'nda ilgili porta izin verin.

## Protokol

Mesajlar ağ üzerinde **tek satır** hâlinde, şu biçimde taşınır:

```
TUR|KULLANICI|ZAMAN|HEDEF|METIN
```

Örnek:

```
Metin|Yunus|2026-11-29T19:03:38.1234567+03:00||Merhaba, ben Yunus.
Ozel|Yunus|2026-11-29T19:03:47.7654321+03:00|Ayse|Bu mesaji sadece sen görüyorsun.
```

- Metinlerdeki `|`, `&`, satır sonu karakterleri kaçış dizileriyle (`&cizgi;`,
  `&amp;`, `&cr;`, `&lf;`) korunur; böylece ayıraç bozulmaz.
- Mesaj türleri: `Katilim`, `Ayrilma`, `Metin`, `Ozel`, `Sistem`, `Hata`, `KullaniciListesi`.

## Temel özellikler

**Asgari gereksinimler**

- Sunucu: **Başlat / Durdur**, port seçimi, yeşil **ÇALIŞIYOR** – gri **DURDURULDU** göstergesi
- Bağlı istemciler `ListView`'da: **kullanıcı adı, IP:port, bağlanma zamanı**
- Sunucu günlüğü (bağlantı, katılım, ayrılma, mesaj, hata kayıtları)
- Gelen mesajların **tüm istemcilere yayınlanması**, giriş/çıkış bildirimleri
- İstemci: IP + port + kullanıcı adı ile **Bağlan**, **Bağlantıyı Kes**
- Mesajların **zaman damgasıyla** listelenmesi, `Enter` ile gönderme
- Bağlantı durumu göstergesi (yeşil **BAĞLI** / gri **BAĞLI DEĞİL**)
- Hata durumları çökmeden bildirilir: sunucu kapalı, bağlantı koptu,
  **aynı kullanıcı adı**, geçersiz kullanıcı adı, port dolu

**İsteğe bağlı olarak eklenenler**

- **Çoklu istemci** aynı odada (test sırasında sunucu + 2 istemci çalıştırıldı)
- **Özel mesaj**: `/ozel kullanici mesaj` — yalnızca gönderene ve alıcıya iletilir,
  listede mor renkle gösterilir
- **Sohbet geçmişini dosyaya kaydetme** (istemcide "Geçmişi Kaydet")
- **Odadakiler paneli**: sunucu her değişiklikte güncel kullanıcı listesini yayınlar
- Sunucudan **duyuru gönderme** (odadaki herkese sistem mesajı)
- Mesaj türüne göre renklendirme (sistem = mavi, hata = kırmızı, özel = mor,
  katılım = yeşil, ayrılma = kahverengi)

## Sınıf yapısı

| Sınıf | Proje | Sorumluluk |
| --- | --- | --- |
| `MesajTuru` | ChatOrtak | Mesaj türlerini belirten `enum` |
| `Mesaj` | ChatOrtak | Mesaj modeli. `Kodla()` / `Coz()` ile ağ biçimine dönüşüm, `ToString()` ezmesi ile ekranda gösterim |
| `Protokol` | ChatOrtak | Varsayılan port, kullanıcı adı doğrulama, `/ozel` komutunu çözme, kullanıcı listesi birleştirme |
| `BagliIstemci` | ChatSunucu | Tek bir soketi, akışları ve kullanıcı bilgisini sarmalar. Yazma işlemleri `SemaphoreSlim` ile korunur |
| `SunucuMotoru` | ChatSunucu | `TcpListener` ile async kabul döngüsü, her istemci için ayrı dinleme görevi, yayın, özel mesaj, kullanıcı adı çakışma denetimi. `Gunluk`, `IstemcilerDegisti`, `MesajIsledi`, `DurumDegisti` olaylarını yayınlar |
| `SunucuFormu` | ChatSunucu | Yalnızca arayüz: düğmeler, istemci listesi, günlük, durum göstergesi |
| `IstemciMotoru` | ChatIstemci | `TcpClient` ile async bağlantı, arka planda satır okuma döngüsü, mesaj gönderme. `MesajAlindi`, `BaglantiKesildi`, `DurumDegisti` olayları |
| `IstemciFormu` | ChatIstemci | Yalnızca arayüz: bağlantı alanları, mesaj listesi, odadakiler paneli, geçmişi kaydetme |

### Neden `Invoke` gerekiyor?

Ağ okuma döngüleri `Task` içinde, yani **arayüz iş parçacığının dışında** çalışır.
Windows Forms denetimleri yalnızca kendilerini oluşturan iş parçacığından
güncellenebilir. Bu yüzden motorlardan gelen olaylar doğrudan denetim
güncellemez; her iki formda da şu yardımcı metot kullanılır:

```csharp
private void GuvenliCalistir(Action islem)
{
    if (IsDisposed || Disposing) { return; }
    if (InvokeRequired) { BeginInvoke(islem); return; }
    islem();
}
```

## Ekran görüntüleri

Aşağıdaki görüntüler **tek seferde çalıştırılan sunucu + 2 istemci** oturumundan alınmıştır.

**Sunucu — iki bağlı istemci ve günlük**

![Sunucu](screenshots/01-sunucu.png)

**İstemci 1 (Yunus) — özel mesajı gönderen taraf**

![İstemci Yunus](screenshots/02-istemci-yunus.png)

**İstemci 2 (Ayşe) — aynı sohbet, özel mesaj mor renkte**

![İstemci Ayşe](screenshots/03-istemci-ayse.png)

**Ayşe bağlantıyı kesince sunucunun ayrılma bildirimi ve güncellenen liste**

![Ayrılma bildirimi](screenshots/04-sunucu-ayrilma-bildirimi.png)

## Bilinen sınırlamalar / geliştirme notları

- **Şifreleme yoktur.** Mesajlar ağda düz metin olarak gider. Gerçek bir uygulamada
  TLS (`SslStream`) kullanılmalıdır. Bu proje ders kapsamında yerel ağ/`localhost`
  üzerinde çalışacak şekilde tasarlanmıştır.
- Kimlik doğrulama yoktur; kullanıcı adı yalnızca benzersizlik için denetlenir.
- Tek oda desteklenir; çoklu oda (kanal) yoktur.
- Mesaj geçmişi sunucuda tutulmaz; sonradan bağlanan istemci önceki mesajları görmez.
  İstemci kendi gördüğü geçmişi dosyaya kaydedebilir.
- Sunucu günlüğü bellekte en fazla 1000 satır tutar, eski satırlar düşer.
- Çok büyük dosya/ikili veri aktarımı desteklenmez; protokol satır tabanlıdır.

## Öğrenci

**Yunus Emeç** — **235541044** — YMH219 Nesne Tabanlı Programlama
