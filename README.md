# NvhRealty: ASP.NET Core MVC + MSSQL Emlak Sitesi

[nvhny.com](https://www.nvhny.com/) (RealtyMX/ColdFusion tabanlı bir New York emlak sitesi), REA ile tersine
mühendislik yapılarak ASP.NET Core 8 MVC ve Microsoft SQL Server ile yeniden yazıldı.
Analizin ayrıntıları: [docs/reverse-engineering-report.md](docs/reverse-engineering-report.md).

## Özellikler

**Ziyaretçi sitesi**
- Anasayfa: slider, hızlı arama, "Neden bizimle çalışmalısınız?" bölümü, son satılık ve kiralık ilanlar.
- İlanlar: Satılık, Kiralık, Ticari, Açık Ev ve Kısa Dönem listeleri.
  - Orijinal sitedeki tüm filtreler: semt seçici, yatak odası, banyo, fiyat, kaynak, durum, mülk tipi, bina ve daire özellikleri, evcil hayvan.
  - 6 sıralama seçeneği, Liste / Harita / Bölünmüş görünüm (Leaflet + OpenStreetMap), sayfalama.
  - "Uyarı Oluştur" ile aramayı kaydetme.
- İlan detayı: galeri, özellikler, danışman kartı, bilgi formu, benzer ilanlar, favorilere ekleme.
- Danışmanlar: alfabetik gezinme, dil ve isim filtresi, profil (hakkında, ilanlar, yorumlar, iletişim), V-Card indirme.
- Blog (Faydalı İpuçları) ve Haberler (yıl/ay arşivi), Müşteri Yorumları, CMS sayfaları.
- Formlar: İletişim, Mülkünü Listele, Kariyer başvurusu (lisans durumu ile).
- Üyelik: kayıt (kiralık/satılık ilgisi), giriş, favoriler.
- Eski `index.cfm?page=...` adresleri yeni rotalara 301 ile yönlendirilir.

**Yönetim paneli (`/admin`, Admin rolü)**
- Özet ekranı.
- İlan, danışman, blog/haber, yorum ve sayfa yönetimi (CRUD, fotoğraf yükleme).
- Gelen kutusu: mesajlar, kariyer başvuruları, arama uyarıları.
- Site ayarları: şirket adı, adres, telefon, sosyal medya.
- **Canlı Destek** (`/admin/chat`): ziyaretçi sohbetleri, okunmamış sayısı, yanıtlama, sohbeti sonlandırma.

**Gerçek zamanlı (SignalR)**
- Sağ altta **canlı destek paneli**. Ziyaretçi ve danışman anında yazışır.
- Kullanıcı **kendi mesajını düzenleyebilir** veya silebilir. Değişiklik karşı tarafa anında yansır. Yetki sunucuda kontrol edilir: kimse başkasının mesajını değiştiremez.
- "Yazıyor…" göstergesi.
- İlan detay sayfası: yönetici fiyatı veya durumu değiştirince sayfa yenilenmeden güncellenir.
- **Okubeni** (`/okubeni`): projenin adım adım nasıl yapıldığını anlatan Bootstrap accordion sayfası.

## Teknoloji

- .NET 8, ASP.NET Core MVC (Razor), ASP.NET Core Identity, **SignalR**
- Entity Framework Core 8 + **SQL Server** (code-first migration)
- Onion mimari, Repository + **Unit of Work**, Specification, SOLID
- Bootstrap 5, jQuery validation, Leaflet
- xUnit + `WebApplicationFactory` entegrasyon testleri, SignalR istemcisiyle hub testleri

## Mimari (Onion)

```
            ┌──────────────────────────────────────────┐
            │ Web  (MVC, SignalR hub'ları, Identity UI)│
            │   ┌──────────────────────────────────┐   │
            │   │ Dal (EF Core, Repository, UoW,   │   │
            │   │      Identity, Migration, Seed)  │   │
            │   │   ┌──────────────────────────┐   │   │
            │   │   │ Bll (servisler, arayüzler│   │   │
            │   │   │      specification)      │   │   │
            │   │   │   ┌──────────────────┐   │   │   │
            │   │   │   │ Model (entity)   │   │   │   │
            │   │   │   │  ┌────────────┐  │   │   │   │
            │   │   │   │  │    Core    │  │   │   │   │
            │   │   │   │  └────────────┘  │   │   │   │
            │   │   │   └──────────────────┘   │   │   │
            │   │   └──────────────────────────┘   │   │
            │   └──────────────────────────────────┘   │
            └──────────────────────────────────────────┘
                 Bağımlılıklar yalnızca içe doğru
```

| Proje | Katman | Bağımlı olduğu | İçerik |
|---|---|---|---|
| `NvhRealty.Core` | Ortak soyutlamalar | hiçbir proje | `IEntity`, `BaseEntity`, `IRepository<T>`, `IUnitOfWork`, `PagedResult`, `OperationResult`, `IDateTimeProvider`, `IFileStorage` |
| `NvhRealty.Model` | Domain | Core | Her entity ayrı dosyada (`Entities/Listing.cs`, `Entities/Agent.cs` ...), enum'lar `Enums/` altında |
| `NvhRealty.Bll` | Application | Core, Model | Servis arayüzleri ve uygulamaları, repository arayüzleri, `IAppUnitOfWork`, `ListingSpecification`, `IListingChangeNotifier` |
| `NvhRealty.Dal` | Infrastructure | Core, Model, Bll | `AppDbContext`, tablo başına `IEntityTypeConfiguration`, repository'ler, `UnitOfWork`, `TimestampInterceptor`, Identity (`ApplicationUser`), migration'lar, seed |
| `NvhRealty.Web` | Presentation | Bll; Dal yalnızca kayıt (`AddDal`) ve Identity için | Controller'lar, view'lar, `ChatHub`, `ListingHub`, `SignalRListingChangeNotifier`, `LocalFileStorage` |

SOLID'in projedeki karşılıkları:
- **S:** Controller yalnızca HTTP; kural servislerde; zaman damgası interceptor'da.
- **O:** Özel repository'ler genel `Repository<T>`'den türer; yeni bildirim kanalı `IListingChangeNotifier` ile eklenir.
- **L:** `IAppUnitOfWork`, `IUnitOfWork` yerine her yerde kullanılabilir.
- **I:** `IReadRepository<T>` ve `IRepository<T>` ayrı.
- **D:** Bll, EF Core'u ve SignalR'ı bilmez; arayüzlere bağlıdır.

## Kurulum

### Visual Studio (önerilen)

1. `NvhRealty.sln` dosyasını açın. Başlangıç projesi **NvhRealty.Web**.
2. **F5**'e basın.
3. Uygulama açılırken LocalDB'de `NvhRealty` veritabanını **otomatik oluşturur**, tabloları kurar (migration) ve demo verileri ekler.
4. Giriş: `admin@example.com` / `Admin12345` → `/admin`, canlı destek için `/admin/chat`.

LocalDB, Visual Studio'nun "ASP.NET and web development" iş yüküyle birlikte gelir.

### 1. Veritabanı

Windows'ta LocalDB hazırdır. Varsayılan bağlantı dizesi `(localdb)\MSSQLLocalDB` kullanır.

Docker ile SQL Server için:

```bash
docker compose up -d
```

Ardından bağlantı dizesini ortam değişkeniyle verin:

```bash
export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=NvhRealty;User Id=sa;Password=Your_strong_Passw0rd;TrustServerCertificate=True"
```

### 2. Çalıştırma

```bash
dotnet run --project src/NvhRealty.Web
```

İlk açılışta migration'lar otomatik uygulanır ve demo veriler eklenir (`Database:MigrateAndSeedOnStartup`).
Bu veriler: 6 bölge, 189 semt, 5 danışman, 48 ilan, blog yazıları, yorumlar ve 13 CMS sayfası.

- Geliştirme ortamındaki yönetici hesabı `appsettings.Development.json` dosyasında tanımlı: `admin@example.com` / `Admin12345`.
- Canlı ortamda `Admin__Email` ve `Admin__Password` ortam değişkenlerini kullanın.

SQL'i elle uygulamak isterseniz idempotent betik [database/schema.sql](database/schema.sql) dosyasındadır:

```bash
dotnet tool restore
dotnet ef migrations script --idempotent -p src/NvhRealty.Dal -s src/NvhRealty.Web -o database/schema.sql
```

### 3. Testler

```bash
dotnet test
```

Testler EF InMemory veritabanıyla çalışır (SQL Server gerekmez). Kapsadıkları:
- tüm genel sayfalar (Okubeni dahil),
- arama filtresi,
- eski URL yönlendirmeleri,
- iletişim formunun kaydı,
- yönetici girişi ve panel sayfaları,
- `ChatService` düzenleme yetkisi: ziyaretçi ve danışman yalnızca kendi mesajını düzenleyebilir,
- `ChatHub` uçtan uca (SignalR istemcisiyle): gönderme, düzenleme, canlı yayın, yetkisiz erişim,
- Unit of Work transaction'ı ile ilan güncelleme (fotoğraflar değişir, `CreatedAt` korunur).

Yeni migration eklemek için:

```bash
dotnet ef migrations add <Ad> -p src/NvhRealty.Dal -s src/NvhRealty.Web -o Migrations
```

## Proje yapısı

```
src/
  NvhRealty.Core/     Entities/ Repositories/ UnitOfWork/ Results/ Abstractions/
  NvhRealty.Model/    Entities/ (her entity ayrı dosya)  Enums/
  NvhRealty.Bll/      Services/ Services/Interfaces/ Repositories/ UnitOfWork/ Specifications/ Models/ Abstractions/
  NvhRealty.Dal/      Context/ Configurations/ Repositories/ UnitOfWork/ Interceptors/ Identity/ Seed/ Migrations/
  NvhRealty.Web/      Controllers/ Areas/Admin/ Hubs/ Infrastructure/ Views/ wwwroot/
tests/NvhRealty.Tests/  Entegrasyon, servis ve SignalR hub testleri
database/schema.sql     MSSQL şema betiği (idempotent)
docs/                   Tersine mühendislik raporu
```

## Not

Orijinal sitedeki metinler, kişi isimleri, müşteri yorumları ve görseller ilgili şirkete aittir ve projeye
**kopyalanmadı**. Yapı, işlevler, rota ve veri modeli birebir alındı. İçerik ise kurgusal demo verisidir.
Kendi içeriğinizi yönetim panelinden ekleyebilirsiniz.
