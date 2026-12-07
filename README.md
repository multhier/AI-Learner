# WebKöy

Neocities tarzı, ücretsiz kişisel web sitesi barındırma platformu. **ASP.NET Core 8 MVC**, **Entity Framework Core** ve **Microsoft SQL Server** ile yazıldı.

Kullanıcılar kaydolur, `kullanici.sitealanadi.com` adresinde bir site alır, HTML/CSS/JS dosyalarını tarayıcıdan yükleyip düzenler. Diğer siteleri keşfedip takip edebilir, beğenebilir ve yorum bırakabilir.

## Özellikler

| Alan | İçerik |
|---|---|
| Hesap | Kayıt (site adı = kullanıcı adı, ilgi alanı etiketleri, hCaptcha), giriş, e-posta doğrulama, şifre sıfırlama, hesap kilitleme, kalıcı hesap silme |
| Dosya yöneticisi | Çoklu dosya ve klasör yükleme, sürükle-bırak, klasör oluşturma, yeniden adlandırma ve taşıma, silme, kota çubuğu |
| Canlı düzenleyici (SignalR) | CodeMirror, Ctrl+S ile SignalR üzerinden kaydetme, canlı önizleme, aynı dosya başka sekmede değişince otomatik güncelleme ve **çakışma koruması** (SHA-1 temel sürüm) |
| Destek sohbeti (SignalR) | Sağ altta konuşma paneli; kullanıcı ↔ yönetim ekibi canlı mesajlaşma, **mesajları sonradan düzenleme**, yöneticiler için `/admin/support` ekranı |
| Yayınlama | `{site}.{SitesDomain}` adresinden sunum, `/about` → `about.html` / `about/index.html`, özel `not_found.html`, ETag/304 |
| Topluluk | Keşfet sayfası (7 sıralama, etiket, arama), site profili, takip, beğeni, yorum, görüntülenme (IP başına günde 1) ve istek (hits) sayacı |
| Geliştirici API'si | Site başına API anahtarı; `upload`, `create_directory`, `rename`, `delete`, `list`, `download`, `info`, `upload_hash`. Neocities API'siyle aynı sözleşme ([/developers](src/WebKoy.Web/Views/Home/Developers.cshtml)) |
| Moderasyon | Şikayet etme, yönetici paneli, siteyi askıya alma (HTTP 451) |
| Güvenlik | Ayrı alan adında kullanıcı içeriği, CSRF koruması, rate limiting, yol doğrulama (path traversal), dosya türü beyaz listesi, kota ve dosya sayısı sınırı |

## Neocities analizi

Neocities'in dışarıdan gözlenebilen davranışı [REA](https://github.com/morluto/rea) ile kayıt altına alındı. Bulgular ve WebKöy ile karşılaştırması: [docs/neocities-analiz.md](docs/neocities-analiz.md). Analiz yalnızca herkese açık sayfaları kapsar; Neocities'in kaynak kodu kullanılmadı.

## Mimari — Soğan (Onion)

Bağımlılıklar yalnızca içe doğrudur. `ArchitectureTests` bu kuralı derlenmiş assembly'ler üzerinden doğrular.

| Proje | Halka | İçerik | Bağımlı olduğu |
|---|---|---|---|
| `WebKoy.Core` | Ortak soyutlamalar | `IEntity`, `BaseEntity`, `IRepository<T>`, `IUnitOfWork`, `BusinessException`, `PagedResult` | hiçbir proje |
| `WebKoy.Model` | Domain | Her entity **ayrı dosyada** (`Site.cs`, `SiteFile.cs`, `ChatMessage.cs`...), enum'lar, alan kuralları (`SitePath`, `SiteNameRules`, `FileTypePolicy`, `TagRules`) | Core |
| `WebKoy.Bll` | Application | Servis arayüzleri + uygulamaları, entity başına repository arayüzleri, `IAppUnitOfWork`, DTO'lar, altyapı portları (`IFileStorage`, `IEmailSender`, `ICaptchaVerifier`, `IHitCounter`) | Core, Model |
| `WebKoy.Dal` | Infrastructure | `AppDbContext`, entity başına `IEntityTypeConfiguration`, repository'ler, `AppUnitOfWork`, Identity, migration'lar, `LocalFileStorage`, SMTP, hCaptcha, `DbInitializer` | Core, Model, Bll |
| `WebKoy.Web` | Presentation (MVC) | Controller'lar, Razor view'lar, SignalR hub'ları (`ChatHub`, `EditorHub`), `UserSiteMiddleware` | Bll; Dal yalnızca kayıt (`AddDal`) ve Identity için |

**Unit of Work:** repository'ler değişiklikleri izler, `IAppUnitOfWork.SaveChangesAsync()` tek seferde yazar. Kayıt ve hesap silme gibi çok adımlı işlemler `ExecuteInTransactionAsync` içinde (SQL Server retry stratejisiyle uyumlu) çalışır.

**SOLID:** her servis tek iş yapar (SRP); dosya deposu gibi altyapılar arayüz arkasındadır, yeni uygulama eklemek iş kodunu değiştirmez (OCP); repository'ler ortak `EfRepository<T>` sözleşmesini korur (LSP); küçük, entity'ye özel arayüzler (ISP); controller ve hub'lar yalnızca Bll arayüzlerini bilir (DIP).

Projenin adım adım hikâyesi (neden başlandı, hangi karar neden verildi) uygulamadaki **/okubeni** sayfasında Bootstrap açılır listeyle anlatılır.

```
                 ┌────────────── webkoy.com (Panel: MVC + Identity çerezi + SignalR /hubs/chat, /hubs/editor)
 Tarayıcı ──► Kestrel ─┤
                 └────────────── *.webkoy.site (UserSiteMiddleware: yalnızca GET/HEAD, çerez yok)
```

**Neden iki ayrı alan adı?** Kullanıcılar kendi JavaScript'lerini yayınlıyor. Panel ile kullanıcı siteleri aynı kayıtlı alan adında olursa, kötü niyetli bir site panel oturumlarına saldırabilir. Neocities ve GitHub Pages bu yüzden ayrı alan adı kullanır (`github.io`). Kullanıcı sitesi alan adını ayrıca [Public Suffix List](https://publicsuffix.org/submit/)'e eklemeniz önerilir.

### Veritabanı tabloları

`AspNetUsers` (Identity) · `Sites` · `SiteFiles` · `Tags` / `SiteTags` · `Follows` · `Likes` · `Comments` · `Reports` · `ChatConversations` · `ChatMessages`

## Visual Studio ile çalıştırma (F5)

1. `WebKoy.sln`'yi Visual Studio 2022'de açın (başlangıç projesi `WebKoy.Web`).
2. **F5**. Geliştirme bağlantısı VS ile gelen **SQL Server LocalDB**'dir (`Server=(localdb)\MSSQLLocalDB;Database=WebKoy`).
3. Açılışta veritabanı **yoksa oluşturulur**, tüm migration'lar uygulanır, `Admin` rolü ve yönetici hesabı eklenir:
   `admin@webkoy.local` / `Admin12345` (yalnızca `appsettings.Development.json` → `Seed`; üretimde boş bırakın).
4. Panel: <http://localhost:5080> · Kullanıcı siteleri: `http://<siteadi>.sites.localhost:5080`

## Komut satırıyla çalıştırma

```bash
# SQL Server (LocalDB yoksa, ör. Linux/macOS)
docker run -d --name wk-sql -e ACCEPT_EULA=Y -e 'MSSQL_SA_PASSWORD=WebKoy_Dev_123!' -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
export ConnectionStrings__Default="Server=localhost,1433;Database=WebKoy;User Id=sa;Password=WebKoy_Dev_123!;TrustServerCertificate=True"

cd src/WebKoy.Web && dotnet run
```

Tümünü Docker ile: `docker compose up --build` → <http://localhost:8080>

Testler: `dotnet test` (birim, entegrasyon, mimari ve sohbet testleri)

Yeni migration: `dotnet ef migrations add <Ad> -p src/WebKoy.Dal -s src/WebKoy.Dal -o Migrations`

## Yayına alma kontrol listesi

1. **İki alan adı:** `webkoy.com` (panel) ve `webkoy.site` (kullanıcı siteleri).
2. **DNS:** `webkoy.com` ve `*.webkoy.site` için A/AAAA kayıtları.
3. **TLS:** `*.webkoy.site` için wildcard sertifika (Let's Encrypt DNS-01 doğrulaması; Caddy veya Traefik bunu otomatik yapar).
4. **Ters vekil sunucu** (Nginx, Caddy veya YARP): her iki alan adını da uygulamaya yönlendirin. `ForwardedHeaders` yapılandırmasında yalnızca kendi vekil sunucunuzun IP'sine güvenin (`Program.cs`).
5. **Ayarlar** (ortam değişkeni veya gizli anahtar yöneticisi ile):
   - `ConnectionStrings__Default`
   - `Platform__PanelHost=webkoy.com`, `Platform__SitesDomain=webkoy.site`, `Platform__SitesScheme=https`
   - `Platform__StorageRoot=/data/sites` (kalıcı disk) ve `Platform__AdminEmails__0=siz@...`
   - `Smtp__Host`, `Smtp__User`, `Smtp__Password`, `Smtp__From` (e-posta doğrulaması ve şifre sıfırlama için gerekli)
   - `Captcha__SiteKey`, `Captcha__Secret` ([hCaptcha](https://www.hcaptcha.com/) anahtarları; boş bırakılırsa CAPTCHA devre dışı kalır)
6. **Yedekleme:** MSSQL yedekleri ve `StorageRoot` klasörü birlikte yedeklenmeli.
7. **Kullanım koşulları ve KVKK metni:** `Views/Home/Terms.cshtml` bir şablondur, hukukçuya gözden geçirtin.
8. Birden fazla sunucuya ölçeklenirken:
   - `LocalFileStorage` yerine S3 veya Azure Blob uygulaması yazın (`IFileStorage`).
   - Data Protection anahtarlarını ortak bir yerde saklayın (`AddDataProtection().PersistKeysTo...`).
   - Bellek içi önbellek ve sayaçlar yerine Redis kullanın.

## Yol haritası (henüz yok)

- Etkinlik akışı (site güncellemeleri, takipler) ve profil duvarında beğeniler (Neocities'te var, bkz. analiz).
- Bahşiş (tip) ve ücretli destekçi planı.
- Site ekran görüntüleri (keşfet sayfası için Playwright ile arka plan işi).
- Özel alan adı bağlama (CNAME doğrulaması ve otomatik TLS).
- WebDAV veya SFTP ile dosya yükleme, ZIP olarak indirme, komut satırı aracı (API hazır).
- Site aktivite akışı ("takip ettiğin siteler güncellendi").
- Ücretli plan (daha fazla kota ve özel alan adı).
