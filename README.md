# YMH219-ChatApp

TCP üzerinden çalışan, odalı ve özel mesaj destekli bir istemci-sunucu sohbet uygulaması. C# ve Windows Forms ile geliştirilmiştir.

Çözüm iki ayrı projeden oluşur:

- **ChatSunucu:** Bağlantıları kabul eder, mesajları ilgili odaya dağıtır, bağlı kullanıcıları listeler ve mesaj geçmişini dosyaya kaydeder.
- **ChatIstemci:** Kullanıcının sunucuya bağlanıp mesajlaştığı arayüzdür.
-----------------------------------------------------------------------
## Ekran Görüntüleri

### Sunucu ve iki istemci birlikte çalışırken
![Genel görünüm](screenshots/01-genel-gorunum.png)
![Genel görünüm2](screenshots/01-genel-gorunum2.png)

### Özel mesajlaşma(Mesaj 3. bir kişinin chat ekranında gözükmez(ÖZEL kodlu).)
![Özel mesaj](screenshots/02-ozel-mesaj.png)

### Aynı kullanıcı adıyla girişin reddedilmesi
![Kullanıcı adı kontrolü](screenshots/03-ayni-kullanici-adi.png)

### Sunucu bağlantısı koptuğunda istemcinin durumu
![Bağlantı kesildi](docs/screenshots/04-baglanti-kesildi.png)
-----------------------------------------------------------------------
## Kullanılan Teknolojiler

- C# ve .NET (.NET 7 veya üzeri gerekir)
- Windows Forms
- `System.Net.Sockets` (`TcpListener`, `TcpClient`, `NetworkStream`)
- `StreamReader` / `StreamWriter`
- `async` / `await`, `CancellationToken`, `SemaphoreSlim`, `ConcurrentDictionary`

Harici NuGet paketi kullanılmamıştır.
-----------------------------------------------------------------------
## Kurulum ve Çalıştırma

1. Depoyu klonlayın ve çözümü Visual Studio ile açın.
   ```
   git clone https://github.com/<kullanici-adi>/YMH219-ChatApp.git
   ```
2. **ChatSunucu** projesini çalıştırıp **Başlat** butonuna basın. Sunucu 5000 portunda dinlemeye başlar ve durum etiketi "Sunucu Aktif" olur.
3. **ChatIstemci** projesini çalıştırın. Birden fazla istemci açmak için Visual Studio'da projeye sağ tıklayıp *Debug > Start New Instance* seçeneğini kullanın. Derlenmiş `.exe` dosyasını birden fazla kez çalıştırmak da olur.
4. İstemcide IP adresi, kullanıcı adı ve oda seçip **Bağlan** butonuna basın.
   - Aynı bilgisayarda deneme için IP adresi: `127.0.0.1`
   - Aynı yerel ağdaki başka bir bilgisayardan bağlanmak için sunucu bilgisayarın IP adresi yazılır. Sunucu bilgisayarda Windows Güvenlik Duvarı'nda 5000 numaralı TCP portuna izin verilmelidir.
5. Mesajı yazıp **Mesaj Gönder** butonuna basın.
-----------------------------------------------------------------------
## Temel Özellikler

- Kullanıcı adı ile sunucuya bağlanma. Aynı kullanıcı adı (büyük/küçük harf fark etmeksizin) ikinci kez kullanılamaz.
- Odalar (Genel, Yazilim, Oyun, Muhabbet) ve çalışma sırasında odaya geçiş.
- Mesajlar zaman bilgisiyle gösterilir (`[HH:mm:ss] kullanıcı: mesaj`).
- Özel mesaj gönderme. Mesaj yalnızca alıcıya ve gönderene gider.
- İstemcide bulunulan odadaki kullanıcıların listesi. Biri girip çıktığında ve oda değiştirdiğinde otomatik güncellenir.
- Sunucu ekranında bağlı istemcilerin kullanıcı adı ve oda bilgisinin listelenmesi, ayrıca sunucu olay kaydı.
- Tüm mesajların sunucuda `ChatGecmisi.txt` dosyasına tarih-saat ve oda bilgisiyle kaydedilmesi.
- Bağlantı hatalarında (yanlış IP, sunucunun kapalı olması, bağlantının kopması) uygulama kapanmaz. Kullanıcıya mesaj gösterilir ve arayüz bağlantısız duruma döner.
- Sunucu ve istemci tarafında async/await ile arayüzü kilitlemeyen ağ iletişimi.
-----------------------------------------------------------------------
## Mimari ve Haberleşme Protokolü

| Dosya | Görevi |
|---|---|
| `ChatSunucu/SunucuYonetici.cs` | Bağlantı kabulü, oturum yönetimi, mesaj dağıtımı, dosyaya kayıt |
| `ChatSunucu/Form1.cs` | Sunucu arayüzü (başlat/durdur, olay kaydı, bağlı kullanıcı listesi) |
| `ChatIstemci/IstemciYonetici.cs` | Sunucuya bağlanma, gönderme ve dinleme, olayları arayüze iletme |
| `ChatIstemci/Form1.cs` | İstemci arayüzü |

Taraflar satır tabanlı, `|` ile ayrılmış bir metin protokolü kullanır. Her komut tek satırdır.

| Yön | Komut | Açıklama |
|---|---|---|
| İstemci → Sunucu | `GIRIS\|kullanici\|oda` | Bağlantıdan sonra gönderilen ilk satır |
| İstemci → Sunucu | `MESAJ\|metin` | Bulunulan odaya mesaj |
| İstemci → Sunucu | `OZEL\|alici\|metin` | Özel mesaj |
| İstemci → Sunucu | `ODA\|oda` | Oda değiştirme isteği |
| İstemci → Sunucu | `KULLANICILAR` | Oda kullanıcı listesi isteği |
| Sunucu → İstemci | `KULLANICILAR\|ali,veli` | Odadaki kullanıcı listesi |
| Sunucu → İstemci | `ODA_OK\|oda` | Oda değişikliği onayı |
| Sunucu → İstemci | `HATA\|açıklama` | Hata bildirimi |

Sunucu tarafında her istemci bir `KullaniciOturumu` nesnesiyle temsil edilir. Oturumlar thread-safe bir `ConcurrentDictionary` içinde tutulur. Her oturumun kendi gönderme kilidi vardır ve böylece aynı anda gönderilen mesajlar birbirine karışmaz.
-----------------------------------------------------------------------
## Bilinen Sınırlamalar ve Geliştirme Notları

- Port numarası (5000) kod içinde sabittir, arayüzden değiştirilemez.
- Trafik şifrelenmez ve kullanıcı doğrulaması (şifre) yoktur. Uygulama yerel ağda ders amaçlı kullanım için tasarlanmıştır.
- Kullanıcı adı `|` ve `,` karakterlerini içeremez, çünkü bunlar protokolde ayraç olarak kullanılır.
- Mesaj geçmişi dosyaya yazılır ancak istemci bağlandığında eski mesajlar geri yüklenmez.
- Sunucuda `MesajlariDagitAsync` ve `KullaniciListesiniGuncelle` metotları şu an kullanılmamaktadır.
- Enter tuşuyla mesaj gönderme henüz eklenmemiştir.
-----------------------------------------------------------------------
## Öğrenci Bilgileri

- **Ad Soyad: Yusuf TİLLİ** ...
- **Öğrenci No: 260541301** ...
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
