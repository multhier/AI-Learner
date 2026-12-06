# Sözlük — ASP.NET Core MVC · Soğan Mimarisi · SignalR · MSSQL

Başlık/entry tabanlı, canlı güncellenen bir kolektif sözlük. Uygulama içinde **`/okubeni`** sayfası,
projenin nasıl ve neden böyle yapıldığını Bootstrap accordion ile adım adım anlatır.

## Hızlı başlangıç (Visual Studio)

1. `Sozluk.sln`'i Visual Studio 2022 ile aç.
2. `Sozluk.Web`'i başlangıç projesi yap, **F5**'e bas.
3. Veritabanı (`SozlukDb`, SQL Server LocalDB) yoksa **otomatik oluşturulur**, migration'lar uygulanır, örnek veri eklenir.

Hazır hesaplar: `admin` / `Admin123!` (admin) · `ilk yazar` / `Yazar123!` (yazar). Canlıya almadan önce değiştir.

<details>
<summary><strong>1. Neden başladım?</strong></summary>

İstek: incisozluk.co'yu REA (`npx rea-agents setup`) ile tersine mühendislik yapıp ASP.NET Core MVC + MSSQL ile yazmak.
REA kuruldu, ama site Cloudflare bot doğrulamasının arkasında; hem curl hem gerçek tarayıcı "Just a moment…" sayfası aldı.
Korumayı aşmaya çalışmadım, bu yüzden siteden kaynak/HTML/trafik alınamadı. Uygulama sözlük türünün bilinen
davranışlarından sıfırdan yazıldı; sitenin adı, logosu ve içeriği kullanılmadı.
</details>

<details>
<summary><strong>2. Katmanlar (soğan mimarisi)</strong></summary>

| Proje | Halka | Bağımlı olduğu |
|---|---|---|
| `Sozluk.Core` | Ortak soyutlamalar (`IEntity`, `BaseEntity`, `IRepository<T>`, `IUnitOfWork`, `Result`) | hiçbir proje |
| `Sozluk.Model` | Domain — her entity ayrı dosyada | Core |
| `Sozluk.Bll` | Application — servisler, arayüzler, DTO'lar | Core, Model |
| `Sozluk.Dal` | Infrastructure — EF Core, repository'ler, Unit of Work, Identity, migration'lar | Core, Model, Bll |
| `Sozluk.Web` | Presentation — MVC, SignalR hub'ları | Bll; Dal yalnızca kayıt ve Identity için |

`dotnet list reference` çıktısı bu tabloyla birebir aynıdır. Bll ve Model'de EF Core/Identity kullanımı yoktur.
</details>

<details>
<summary><strong>3. Model: entity'ler</strong></summary>

`Sozluk.Model/Entities/` altında tek tek: `Author`, `Topic`, `Entry`, `Vote`, `Favorite`, `Message`, `ChatMessage`, `Report`
ve `Enums/AuthorRole.cs`. Giriş hesabı (`AppUser : IdentityUser<int>`) Dal'da durur ve `Author`'a 1-1 bağlıdır;
böylece domain Identity paketine bağımlı olmaz.
</details>

<details>
<summary><strong>4. Unit of Work</strong></summary>

`ISozlukUnitOfWork` (Bll) tüm repository'leri sunar; `SozlukUnitOfWork` (Dal) hepsini aynı `DbContext` üzerinde oluşturur.
Repository'ler `SaveChanges` çağırmaz; bir iş adımındaki tüm değişiklikler tek `SaveChangesAsync` ile kaydolur.
Çok adımlı işlemler (ör. kayıt: `Author` + `AppUser`) `BeginTransactionAsync` ile tek transaction'da yapılır.
</details>

<details>
<summary><strong>5. SOLID</strong></summary>

- **S** — her entity/servis/repository/konfigürasyon kendi sınıfında ve dosyasında.
- **O** — yeni tablo = yeni `IEntityTypeConfiguration`; yeni bildirim kanalı = yeni `IRealtimeNotifier`. Mevcut kod değişmez.
- **L** — `EntryRepository`, `IRepository<Entry>` beklenen her yerde kullanılabilir.
- **I** — küçük arayüzler: `IVoteService`, `IFavoriteService`, `IReportService`, `ISessionInvalidator`…
- **D** — Bll arayüzlere bağlıdır; somut sınıfları `Program.cs` (composition root) bağlar. `EntryService` SignalR'ı bilmez.
</details>

<details>
<summary><strong>6. SignalR: canlı düzenleme ve sohbet paneli</strong></summary>

- `/hubs/sozluk`: başlık sayfası o başlığın grubuna katılır. Yeni entry, **satır içi düzenleme**, silme ve oylar sayfayı yenilemeden herkese yansır.
- `/hubs/sohbet`: sağ alttaki sohbet paneli. Genel oda + özel mesajlar; kullanıcı kendi mesajını **düzenleyebilir/silebilir**, değişiklik karşı tarafa anında "düzenlendi" etiketiyle gider. Çevrimiçi sayısı gösterilir.
- Akış: Controller/Hub → Bll servisi (kurallar + kayıt) → `IRealtimeNotifier` → `SignalRRealtimeNotifier` (Web) → tarayıcılar.
</details>

<details>
<summary><strong>7. Veritabanı</strong></summary>

- Varsayılan: `Server=(localdb)\MSSQLLocalDB;Database=SozlukDb;...` (`src/Sozluk.Web/appsettings.json`).
- Açılışta `DatabaseInitializer` → `Database.MigrateAsync()` (yoksa oluşturur) + örnek veri.
- Elle kurulum: `database/SozlukDb.sql` (idempotent).
- Docker ile tam SQL Server: `docker compose up --build` → http://localhost:8080
- Yeni migration: `dotnet ef migrations add <Ad> --project src/Sozluk.Dal --startup-project src/Sozluk.Web`
</details>

<details>
<summary><strong>8. Nasıl test edildi?</strong></summary>

Docker'da gerçek SQL Server 2022'ye karşı, veritabanı yokken başlatıldı (DB oluştu, migration uygulandı, veri eklendi).
İki ayrı tarayıcı oturumuyla uçtan uca **31/31** kontrol geçti: kayıt/giriş, başlık/entry, XSS koruması, canlı entry ekleme/düzenleme/oy,
genel ve özel sohbet + düzenleme, moderasyon, yetkisiz erişim ve antiforgery.
Test sırasında bulunup düzeltilen iki hata: Unit of Work'ün dispose sözleşmesi açılışta çökmeye yol açıyordu; sohbet paneli sağ alttaki butonları kapatıyordu.
</details>

<details>
<summary><strong>9. Proje yapısı</strong></summary>

```
src/
  Sozluk.Core/   Entities/ Abstractions/ Results/ Paging/
  Sozluk.Model/  Entities/ (her entity ayrı dosya)  Enums/
  Sozluk.Bll/    Abstractions/{Repositories,Services,Infrastructure}  Services/  Dtos/  Enums/  Common/
  Sozluk.Dal/    Context/ Configurations/ Repositories/ UnitOfWork/ Identity/ Seed/ Migrations/
  Sozluk.Web/    Controllers/ Hubs/ Realtime/ Formatting/ ViewComponents/ Views/ wwwroot/
database/SozlukDb.sql
```
</details>
