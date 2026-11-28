# YMH219-ChatApp

Windows Forms ile yazılmış bir **istemci-sunucu sohbet uygulaması**. `TcpListener` / `TcpClient` ile çalışan bir sunucu ve istemciden oluşur. Kullanıcılar adlarıyla bağlanır, mesajlar saatleriyle gösterilir ve sunucu bağlı istemcileri listeler.

Fırat Üniversitesi, Nesne Tabanlı Programlama (YMH 219) dersi, ek uygulama ödevi (5. ödev).

## Özellikler

- **Tek uygulama, iki mod:** Açılışta giriş ekranından **Sunucu** ya da **İstemci** seçilir. Denemek için program birden fazla kez açılır.
- **Sunucu:**
  - Seçilen portta (varsayılan 5000) başlatılır ve durdurulur.
  - Bağlı istemcileri kullanıcı adı, IP adresi ve bağlanma saatiyle listeler.
  - Gelen tüm mesajları ve katılma/ayrılma bilgilerini mesaj kaydında gösterir.
- **İstemci:**
  - Sunucu IP'si, port ve kullanıcı adıyla bağlanır.
  - **Bağlan**, **Mesaj Gönder** ve **Bağlantıyı Kes** işlevleri var. Mesaj kutusunda Enter'a basmak mesajı gönderir.
  - Gönderilen ve alınan mesajlar saatleriyle görünür, örneğin `[14:05] Ali: selam`.
  - Durum etiketi bağlantının durumunu gösterir: bağlı, bağlantı kesildi, sunucu kapandı, bağlantı koptu.
- **Ortak sohbet odası:** Birden fazla istemci aynı anda bağlanabilir. Her mesaj tüm istemcilere dağıtılır. Bir kullanıcı katıldığında ya da ayrıldığında herkese bildirilir.
- **Mesaj geçmişini kaydetme:** İstemcideki **Geçmişi Kaydet** butonu sohbeti bir `.txt` dosyasına yazar.
- **Hata yönetimi:** Bağlantı hataları uygulamayı kapatmadan kullanıcıya bildirilir (ayrıntılar aşağıda).

## Kullanılan Teknolojiler

- **Dil:** C#
- **Platform:** .NET 10 (`net10.0-windows`)
- **Arayüz:** Windows Forms
- **Geliştirme ortamı:** Visual Studio 2026
- **Ağ:**
  - `TcpListener` / `TcpClient` (`System.Net.Sockets`)
  - `StreamReader` / `StreamWriter` (UTF-8, `AutoFlush = true`)
- **Eşzamansızlık:**
  - `async` / `await` ile kabul ve dinleme döngüleri
  - `Task.Run`
  - `SemaphoreSlim` (aynı akışa aynı anda yazmayı engeller)
  - `lock` (istemci listesi için)
- **Arayüz thread'i:** Ağdan gelen olaylar `BeginInvoke` ile arayüz thread'ine aktarılır.

## Proje Yapısı

| Dosya | Görevi |
|---|---|
| `ChatMessage.cs` | Tek bir mesaj: gönderen, metin, saat. Mesajı ağa giden tek satıra çevirir (`ToLine`) ve geri okur (`FromLine`). |
| `ClientConnection.cs` | Sunucu tarafında bağlı tek bir istemci: soket, okuyucu/yazıcı, kullanıcı adı, IP, bağlanma saati. |
| `ChatServer.cs` | Sunucunun ağ mantığı: dinleme, bağlantı kabul döngüsü, istemci başına dinleme döngüsü, mesajı herkese dağıtma. Forma olaylarla (event) haber verir. |
| `ChatClient.cs` | İstemcinin ağ mantığı: bağlanma, mesaj gönderme, dinleme döngüsü, bağlantı bitişini bildirme. |
| `Form1.cs` | Giriş ekranı: Sunucu / İstemci seçimi. |
| `ServerForm.cs` | Sunucu penceresi: port, Başlat/Durdur, bağlı istemci listesi, mesaj kaydı. |
| `ClientForm.cs` | İstemci penceresi: bağlantı bilgileri, mesaj listesi, gönderme, geçmişi kaydetme. |

Ağ kodu (`ChatServer`, `ChatClient`) formları tanımaz, formlarla yalnızca event'ler üzerinden haberleşir. Formlar da yalnızca arayüzle ilgilenir.

### Protokol

Satır tabanlı, UTF-8 metin protokolü kullanılır:

1. İstemcinin bağlandıktan sonra gönderdiği **ilk satır** kullanıcı adıdır.
2. Sonraki her satır bir mesaj metnidir.
3. Sunucu her mesaja gönderenin adını ve kendi saatini ekler, `gönderen|SS:dd:ss|metin` biçiminde **tüm istemcilere** (gönderen dahil) dağıtır. Böylece her istemcide sıra ve saat aynı olur.

## Çalıştırma

### Gereksinimler

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) ya da .NET masaüstü geliştirme iş yükü kurulu Visual Studio 2026

### Visual Studio ile

1. Depoyu klonlayın:
   ```
   git clone https://github.com/mhmdcngz/YMH219-ChatApp.git
   ```
2. `YMH219-ChatApp.slnx` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın.

### Komut satırıyla

```
cd YMH219-ChatApp
dotnet run
```

### Sohbeti denemek

1. Programı açın ve **Sunucu**'yu seçin. Port 5000 kalabilir, **Başlat**'a basın. Windows Güvenlik Duvarı izin isterse "Özel ağlar" için izin verin.
2. Programı bir kez daha açın ve **İstemci**'yi seçin. Sunucu IP'si `127.0.0.1` kalabilir. Bir kullanıcı adı yazıp **Bağlan**'a basın.
3. İkinci bir istemci için programı tekrar açın ve farklı bir adla bağlanın.
4. İstemcilerden mesaj gönderin. Mesajlar tüm istemcilerde ve sunucunun mesaj kaydında görünür.

Derlenmiş programı açmak için Visual Studio'da derledikten sonra `bin\Debug\net10.0-windows\YMH219-ChatApp.exe` dosyası doğrudan da açılabilir.

### Aynı yerel ağdaki başka bir bilgisayardan bağlanmak

1. Sunucuyu çalıştıran bilgisayarda komut isteminde `ipconfig` yazın ve IPv4 adresini öğrenin, örneğin `192.168.1.20`.
2. Diğer bilgisayardaki istemcide **Sunucu IP** kutusuna bu adresi yazıp bağlanın.
3. Bağlanamazsanız sunucu bilgisayarında Windows Güvenlik Duvarı'nın uygulamaya izin verdiğinden emin olun.

## Ekran Görüntüleri

**Giriş ekranı**

![Giriş ekranı](docs/giris.png)

**Sunucu: iki istemci bağlıyken**

![Sunucu penceresi](docs/sunucu.png)

**İstemci: sohbet sırasında**

![İstemci penceresi](docs/istemci.png)

## Hata Yönetimi

Aşağıdaki durumlar uygulamayı kapatmadan kullanıcıya bildirilir:

| Durum | Davranış |
|---|---|
| Sunucu açık değilken bağlanma | "Sunucuya bağlanılamadı" hata penceresi |
| Geçersiz sunucu adresi / yanıt vermeyen IP | Hata penceresi (en fazla 5 saniyelik zaman aşımı) |
| Boş kullanıcı adı, boş sunucu adresi, adda `\|` karakteri | Uyarı penceresi, bağlanma denenmez |
| Boş mesaj | Gönderilmez |
| Sunucu durdurulur ya da kapanır | İstemcide "Sunucu bağlantıyı kapattı." |
| Bağlantı aniden koparsa (ör. sunucu programı sonlandırılırsa) | İstemcide "Sunucuyla bağlantı koptu." |
| Bir istemcinin bağlantısı koparsa | Sunucu onu listeden çıkarır, diğerlerine "sohbetten ayrıldı" bildirilir |
| Port başka bir uygulama tarafından kullanılıyorsa | Sunucuda "Sunucu başlatılamadı" hata penceresi |
| Geçmiş kaydedilirken dosya hatası | "Dosya kaydedilemedi" hata penceresi |
| Pencere kapatılırken | Sunucu durdurulur / bağlantı düzgün kesilir |

## Sınırlamalar

- **Tek oda:** Herkes aynı odadadır, özel mesaj yoktur.
- **Şifreleme yok:** Mesajlar ağda düz metin olarak gider. Yalnızca güvenilir yerel ağda kullanım içindir.
- **Kimlik doğrulama yok:** Aynı kullanıcı adıyla birden fazla kişi bağlanabilir. Adını "Sunucu" seçen biri sistem mesajlarına benzeyen mesajlar gönderebilir.
- **Geçmiş sunucuda tutulmaz:** Sonradan katılan kullanıcı önceki mesajları görmez. Geçmiş yalnızca istemcide, **Geçmişi Kaydet** ile elle kaydedilir.
- **Sınırlı uzunluk:** Kullanıcı adı en fazla 20, mesaj en fazla 500 karakterdir. Mesajdaki satır sonları boşluğa çevrilir.
- **Sadece IPv4:** Sunucu IPv4 adreslerinden gelen bağlantıları dinler.
- **Hata metinleri:** Bazı hata ayrıntıları .NET'in kendi metinleri olduğu için İngilizce görünebilir.

## Geliştirici

- **Ad Soyad:** Muhammed Cengiz
- **Öğrenci Numarası:** 250541037
