# Sohbet Uygulaması (İstemci-Sunucu Chat) 💬

Nesne Tabanlı Programlama dersi için yaptığım, **TCP/IP** ile çalışan bir istemci-sunucu sohbet uygulaması. Bir pencere sunucu oluyor, istenen sayıda istemci penceresi de bu sunucuya kullanıcı adıyla bağlanıp mesajlaşabiliyor. Aynı bilgisayarda ya da aynı yerel ağdaki farklı bilgisayarlarda çalışıyor.

## Ekran Görüntüleri

**Sunucu penceresi:** Bağlı istemciler (kullanıcı adı, adres, bağlanma saati, mesaj sayısı) ve sunucu kayıtları.

<img src="screenshots/01-sunucu.png" width="700">

**İstemci penceresi:** Saatli mesajlar, özel mesaj (mor), sunucu duyurusu (turuncu) ve çevrimiçi kişiler listesi.

<img src="screenshots/02-istemci.png" width="650">

## Kullanılan Teknolojiler

- C# ve .NET 10
- Windows Forms
- Visual Studio 2026
- **TcpListener** ve **TcpClient** (System.Net.Sockets): sunucu ve istemci bağlantısı için
- **StreamReader / StreamWriter**: ağ üzerinden satır satır mesaj okuyup yazmak için
- **async / await**: bağlantı beklerken ve mesaj okurken pencere donmasın diye
- **System.Text.Json**: mesajları ağdan göndermeden önce JSON'a çevirmek için (.NET'in içinde geliyor, ek NuGet paketi kurmadım)

## Nasıl Çalıştırılır?

1. Projeyi klonlayın:
   ```
   git clone https://github.com/SemanurBuhan/YMH219-ChatApp.git
   ```
2. `SohbetUygulamasi.sln` dosyasını Visual Studio ile açıp **F5** ile çalıştırın.
3. Açılan küçük pencerede **Sunucu Penceresini Aç**'a basın ve **Sunucuyu Başlat** deyin. Windows Güvenlik Duvarı sorarsa izin verin.
4. **Yeni İstemci Penceresi Aç** ile bir veya birden fazla istemci açın.
5. Her istemcide bir kullanıcı adı yazıp **Bağlan**'a basın. Aynı bilgisayarda sunucu adresi `127.0.0.1`, port `5000`.

Başka bir bilgisayardan bağlanmak için başlangıç penceresinde yazan IP adresini istemcinin "Sunucu" kutusuna yazmak yeterli (iki bilgisayar aynı ağda olmalı).

## Özellikler

**Sunucu**
- Seçilen portta başlatılıp durdurulabiliyor. Durum yeşil/kırmızı olarak gösteriliyor.
- Bağlanan istemciler listede görünüyor: kullanıcı adı, IP adresi ve portu, bağlanma saati ve gönderdiği mesaj sayısı.
- Bağlanma, ayrılma ve bütün mesajlar saatiyle "Sunucu Kayıtları" listesine yazılıyor.
- Bütün istemcilere **duyuru** gönderilebiliyor.
- Kayıtlar **TXT dosyasına** kaydedilebiliyor.
- Aynı kullanıcı adıyla ikinci kişi bağlanamıyor, "Sunucu" ve "Herkes" adları kullanılamıyor.

**İstemci**
- Sunucu adresi, port ve kullanıcı adıyla **Bağlan**, **Mesaj Gönder** ve **Bağlantıyı Kes** işlevleri var.
- Gönderilen ve alınan mesajlar **saatiyle** gösteriliyor. Kendi mesajlarım mavi, başkalarının mesajları yeşil, sistem mesajları gri yazılıyor.
- **Çevrimiçi** listesinde sohbetteki herkes görünüyor.
- **Özel mesaj:** "Kime" kutusundan bir kişi seçilince mesaj sadece ona gidiyor. Listede bir isme çift tıklayınca da o kişi seçiliyor.
- Sohbet geçmişi **TXT dosyasına** kaydedilebiliyor.
- Enter tuşu ile mesaj gönderilebiliyor.

**Hata kontrolleri**
- Sunucu kapalıysa ya da adres/port yanlışsa "Sunucuya bağlanılamadı" uyarısı çıkıyor, uygulama kapanmıyor.
- Sunucu 5 saniye içinde cevap vermezse bağlantı denemesi bırakılıyor.
- Sunucu kapanırsa ya da bağlantı koparsa istemcide uyarı çıkıyor ve tekrar bağlanılabiliyor.
- Port başka bir program tarafından kullanılıyorsa sunucu başlatılırken hata mesajı veriliyor.
- Kullanıcı adı boşsa ya da alınmışsa bağlantı reddediliyor ve sebebi gösteriliyor.

## Nasıl Çalışıyor?

Her mesaj `Mesaj` sınıfından bir nesne. Gönderilmeden önce JSON'a çevrilip tek satır olarak ağa yazılıyor, karşı taraf da satırı okuyup tekrar `Mesaj` nesnesine çeviriyor. Mesaj türleri: katılma isteği, kabul, red, genel mesaj, özel mesaj, duyuru, sistem mesajı ve kullanıcı listesi.

Bir istemci mesaj gönderince mesaj önce sunucuya gidiyor. Sunucu, gönderen adını ve saati kendisi koyup mesajı herkese (özel mesajsa sadece alıcıya ve gönderene) dağıtıyor. Bu sayede kimse başkasının adıyla mesaj atamıyor.

## Kodun Yapısı

- **Modeller/Mesaj, MesajTuru:** Ağdan gidip gelen mesaj ve türleri.
- **Ag/Baglanti:** Bir TCP bağlantısı üzerinden mesaj okuma ve gönderme. Aynı anda iki mesaj yazılıp karışmasın diye yazma işlemi sırayla yapılıyor.
- **Ag/BagliIstemci:** `Baglanti` sınıfından kalıtım alıyor. Sunucunun bir istemci hakkında tuttuğu bilgiler (kullanıcı adı, bağlanma saati, mesaj sayısı).
- **Ag/SohbetSunucusu:** TcpListener ile bağlantıları bekliyor, kullanıcı adını kontrol ediyor, mesajları dağıtıyor. Arayüze olaylarla (event) haber veriyor.
- **Ag/SohbetIstemcisi:** TcpClient ile sunucuya bağlanıyor ve gelen mesajları dinliyor.
- **Ag/MesajCevirici:** Mesajı JSON satırına çeviriyor ve geri okuyor.
- **Yardimcilar/DosyaKaydedici:** Kayıtları TXT dosyasına yazıyor.
- **BaslangicFormu, SunucuFormu, IstemciFormu:** Pencereler.

Derste gördüğümüz sınıflar, kalıtım, kapsülleme, listeler, olaylar (event), async/await ve hata yakalama (try-catch) konularını bu projede kullandım.

## Bilinen Sınırlamalar

- Tek bir sohbet odası var, farklı odalar oluşturulamıyor.
- Mesajlar şifrelenmeden gönderiliyor. Sadece ders ve yerel ağ için uygun.
- Sunucu kapatılınca sohbet geçmişi kaybolur, sadece TXT olarak kaydedilen kısım kalır.
- İnternet üzerinden (farklı ağlardaki bilgisayarlar arasında) bağlantı için modem ayarı gerekir. Uygulama sadece aynı bilgisayar ve aynı yerel ağ için denendi.
- Dosya veya resim gönderilemiyor, sadece yazı.

## Hazırlayan

- **Ad Soyad:** Semanur Buhan
- **Öğrenci No:** 250541007
- **Ders:** YMH219 Nesne Tabanlı Programlama
