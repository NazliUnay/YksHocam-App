# YKS Hocam

<a href="README.md"><img src="docs/lang-tr-off.svg" alt="Türkçe" height="28"></a> <a href="README.en.md"><img src="docs/lang-en-on.svg" alt="English" height="28"></a>

A study tracker for students preparing for YKS, the Turkish university entrance exam. It keeps
topic progress, daily plans, pomodoro sessions, notes and habits in one place. The mobile app is
built with Flutter and the server with ASP.NET Web API.

| Home | Topic lists | Pomodoro |
| :---: | :---: | :---: |
| <img src="EkranGoruntuleri/AnaSayfa.png" width="200" alt="Home"> | <img src="EkranGoruntuleri/NotEkrani.png" width="200" alt="Topic lists"> | <img src="EkranGoruntuleri/Pomodoro.png" width="200" alt="Pomodoro"> |

| Daily plan | Calendar | Habit tracking |
| :---: | :---: | :---: |
| <img src="EkranGoruntuleri/Plan.png" width="200" alt="Daily plan"> | <img src="EkranGoruntuleri/Takvim.png" width="200" alt="Calendar"> | <img src="EkranGoruntuleri/AliskanlikAnaliz.png" width="200" alt="Habit tracking"> |

The interface is in Turkish.

## What does it do?

- **Exam countdown:** shows the time left and adds a notification every morning.
- **Topic tracking:** marks finished topics in the TYT and AYT subjects and shows the percentage.
- **Pomodoro:** adjustable work and break times, and a record of finished sessions.
- **Plan and calendar:** daily tasks and important dates.
- **Notes:** short notes grouped by subject.
- **Habits:** marks completed days on a yearly view.

## How does it work?

```mermaid
flowchart LR
    A[Flutter app] -- JSON / HTTP --> B[ASP.NET Web API]
    B -- Entity Framework Core --> C[(SQL Server)]
```

| Folder | Contents |
| --- | --- |
| `yeni` | Flutter app |
| `YksHocamAPI` | Web API, database model and migration |

Passwords are never stored as plain text, the database holds only a salted PBKDF2 hash.
"Remember me" keeps only the email address on the phone.

## Running it

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), SQL Server
Express, [Flutter](https://docs.flutter.dev/get-started/install) (Dart 3.9.2 or newer) and an
Android emulator.

**1. Server**

```bash
git clone https://github.com/NazliUnay/YksHocam-App.git
cd YksHocam-App/YksHocamAPI
dotnet tool install --global dotnet-ef --version 8.*
dotnet ef database update
dotnet run --launch-profile http
```

Swagger opens at `http://localhost:5094/swagger`. If your SQL Server has a different name,
change `DefaultConnection` in `appsettings.json`.

**2. App**

With the emulator running, in a second terminal:

```bash
cd YksHocam-App/yeni
flutter pub get
flutter run
```

| Setting | Location |
| --- | --- |
| Exam date | `YksHocamAPI/appsettings.json`, `SinavTarihi` |
| Server address | `yeni/lib/services/api_config.dart` |

## Limits

- **For local use only, do not expose it to the internet.** Users log in, but the API does not
  verify who is making later requests. It needs token-based authorization and HTTPS before it
  can be published.
- There is no password reset.
- The subject and topic data is not in the repository. On a fresh install the topic screen stays
  empty until the `Dersler` and `Konular` tables are filled.

## Built with

Flutter, Dart, ASP.NET Core 8, Entity Framework Core, SQL Server, Swagger

[LinkedIn](https://www.linkedin.com/in/serife-nazli-unay/)
