# YKS Hocam

<a href="README.md"><img src="docs/lang-tr-on.svg" alt="Türkçe" height="28"></a> <a href="README.en.md"><img src="docs/lang-en-off.svg" alt="English" height="28"></a>

YKS'ye hazırlanan öğrenciler için çalışma takip uygulaması. Konu ilerlemesi, günlük plan,
pomodoro, notlar ve alışkanlıklar tek yerde durur. Mobil uygulama Flutter, sunucu ASP.NET Web
API ile yazıldı.

| Ana sayfa | Konu listeleri | Pomodoro |
| :---: | :---: | :---: |
| <img src="EkranGoruntuleri/AnaSayfa.png" width="200" alt="Ana sayfa"> | <img src="EkranGoruntuleri/NotEkrani.png" width="200" alt="Konu listeleri"> | <img src="EkranGoruntuleri/Pomodoro.png" width="200" alt="Pomodoro"> |

| Günlük plan | Takvim | Alışkanlık takibi |
| :---: | :---: | :---: |
| <img src="EkranGoruntuleri/Plan.png" width="200" alt="Günlük plan"> | <img src="EkranGoruntuleri/Takvim.png" width="200" alt="Takvim"> | <img src="EkranGoruntuleri/AliskanlikAnaliz.png" width="200" alt="Alışkanlık takibi"> |

## Ne yapar?

- **Sınav sayacı:** Sınava kalan süreyi gösterir, her sabah bildirim ekler.
- **Konu takibi:** TYT ve AYT derslerinde biten konuları işaretler, ilerlemeyi yüzdeyle verir.
- **Pomodoro:** Çalışma ve mola süresi ayarlanır, tamamlanan oturumlar kaydedilir.
- **Plan ve takvim:** Günlük görevler ve önemli günler eklenir.
- **Notlar:** Derslere göre ayrılmış kısa notlar tutulur.
- **Alışkanlıklar:** Yapılan günler yıllık görünümde işaretlenir.

## Nasıl çalışır?

```mermaid
flowchart LR
    A[Flutter uygulaması] -- JSON / HTTP --> B[ASP.NET Web API]
    B -- Entity Framework Core --> C[(SQL Server)]
```

| Klasör | İçindekiler |
| --- | --- |
| `yeni` | Flutter uygulaması |
| `YksHocamAPI` | Web API, veritabanı modeli ve migration |

Şifreler düz metin olarak saklanmaz, veritabanında yalnızca tuzlanmış PBKDF2 özeti durur.
"Beni hatırla" telefonda yalnızca e-postayı tutar.

## Çalıştırma

Gerekenler: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), SQL Server
Express, [Flutter](https://docs.flutter.dev/get-started/install) (Dart 3.9.2 veya üstü) ve
Android emülatörü.

**1. Sunucu**

```bash
git clone https://github.com/NazliUnay/YksHocam-App.git
cd YksHocam-App/YksHocamAPI
dotnet tool install --global dotnet-ef --version 8.*
dotnet ef database update
dotnet run --launch-profile http
```

Tarayıcıda `http://localhost:5094/swagger` açılır. SQL Server'ınızın adı farklıysa
`appsettings.json` içindeki `DefaultConnection` değerini değiştirin.

**2. Uygulama**

Emülatör açıkken ikinci bir terminalde:

```bash
cd YksHocam-App/yeni
flutter pub get
flutter run
```

| Ayar | Yeri |
| --- | --- |
| Sınav tarihi | `YksHocamAPI/appsettings.json`, `SinavTarihi` |
| Sunucu adresi | `yeni/lib/services/api_config.dart` |

## Sınırlar

- **Yalnızca yerelde denemek içindir, internete açılmamalıdır.** Giriş yapılır ama API sonraki
  isteklerde kullanıcının kimliğini doğrulamaz. Yayına almadan önce token tabanlı yetkilendirme
  ve HTTPS gerekir.
- Şifre sıfırlama yoktur.
- Ders ve konu listesi depoda yer almaz. Yeni kurulumda konu ekranı, `Dersler` ve `Konular`
  tabloları doldurulana kadar boştur.

## Kullanılanlar

Flutter, Dart, ASP.NET Core 8, Entity Framework Core, SQL Server, Swagger

[LinkedIn](https://www.linkedin.com/in/serife-nazli-unay/)
