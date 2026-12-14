# 📒 Kişisel Staj Günlüğü Uygulaması (ASP.NET MVC)

Bu proje, staj sürecinde yapılan günlük çalışmaları düzenli bir şekilde kaydetmek ve takip etmek amacıyla **ASP.NET MVC mimarisi** kullanılarak geliştirilmiş web tabanlı bir uygulamadır.  
Kullanıcı, her staj günü için yaptığı çalışmaları sisteme ekleyebilir, düzenleyebilir ve görüntüleyebilir.

> **Not:** Bu proje, yazılım öğrenmeye başladığım dönemde, yapay zeka araçları kullanmadan yazdığım ilk web uygulamalarımdan biridir.

---

##  Proje Özeti

Kişisel Staj Günlüğü uygulaması, staj sürecinin dijital ortamda takip edilmesini sağlayan basit ve kullanıcı dostu bir sistem sunar.  
Uygulama, **MVC (Model–View–Controller)** mimarisi esas alınarak geliştirilmiştir.

---

##  Kullanılan Teknolojiler

- **Backend:** ASP.NET Core MVC (.NET 9)
- **Programlama Dili:** C#
- **Veritabanı:** SQL Server
- **Veri erişimi:** ADO.NET (`Microsoft.Data.SqlClient`), parametreli SQL sorguları
- **Frontend:** HTML, CSS, Razor View Engine

---

##  Özellikler

- Günlük staj kayıtlarını ekleme
- Var olan kayıtları güncelleme
- Günlükleri listeleme
- Kayıt silme
- Kullanıcı kaydı, giriş ve oturum yönetimi (session)
- Her kullanıcı yalnızca kendi kayıtlarını görür, düzenler ve siler
- MVC mimarisi ile katmanlı yapı
- Basit ve anlaşılır kullanıcı arayüzü

---

##  Kurulum

1. SQL Server'ı çalıştırın (macOS'ta Docker ile çalıştırdım) ve `StajTakipDB` veritabanında `Users` (`Ad`, `Soyad`, `Email`, `Sifre`) ile `StajGunleri` (`Id`, `GunNo`, `Baslik`, `Aciklama`, `UserEmail`) tablolarını oluşturun.
2. Bağlantı cümlesi koda ya da repoya yazılmaz; `user-secrets` ile verin:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=StajTakipDB;User Id=<kullanıcı>;Password=<şifre>;TrustServerCertificate=True;Encrypt=False;"
```

   Alternatif olarak `ConnectionStrings__DefaultConnection` ortam değişkeni de kullanılabilir.

3. Uygulamayı başlatın:

```bash
dotnet run
```

---

##  Sonradan yapılan düzeltmeler

- Veritabanı bağlantı cümlesi controller'lardan ve `appsettings.json`'dan çıkarıldı; artık yapılandırmadan okunuyor.
- Silme işlemi GET yerine POST + anti-forgery token ile yapılıyor.
- Silme, güncelleme ve kayıt ekleme işlemleri oturumdaki kullanıcıyla sınırlandı; başka bir kullanıcının kaydına id ile erişilemiyor.

##  Bilinen sınırlamalar

- Parolalar veritabanında düz metin olarak saklanıyor; gerçek kullanımda hash'lenmeleri (ör. ASP.NET Core Identity `PasswordHasher`) gerekir.
