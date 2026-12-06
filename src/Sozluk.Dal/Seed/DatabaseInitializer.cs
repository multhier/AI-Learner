using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Infrastructure;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Dal.Context;
using Sozluk.Dal.Identity;
using Sozluk.Model.Entities;
using Sozluk.Model.Enums;

namespace Sozluk.Dal.Seed;

/// <summary>
/// Açılışta veritabanını hazırlar:
/// SQL Server'da migration'ları uygular (veritabanı yoksa oluşturur), boşsa örnek veriyi ekler.
/// </summary>
public sealed class DatabaseInitializer(
    SozlukDbContext db,
    ISozlukUnitOfWork uow,
    UserManager<AppUser> users,
    ISlugGenerator slugs,
    IConfiguration config,
    ILogger<DatabaseInitializer> logger) : IDatabaseInitializer
{
    public async Task InitializeAsync(CancellationToken ct = default)
    {
        if (db.Database.IsSqlServer())
        {
            logger.LogInformation("SQL Server veritabanı migration'ları uygulanıyor...");
            await db.Database.MigrateAsync(ct);
        }
        else
        {
            await db.Database.EnsureCreatedAsync(ct);
        }

        if (await db.Authors.AnyAsync(ct)) return;

        logger.LogInformation("Veritabanı boş, örnek veri ekleniyor.");
        var admin = await CreateUserAsync("admin", "admin@sozluk.local", config["Seed:AdminPassword"] ?? "Admin123!", AuthorRole.Admin, ct);
        var yazar = await CreateUserAsync("ilk yazar", "yazar@sozluk.local", config["Seed:YazarPassword"] ?? "Yazar123!", AuthorRole.Yazar, ct);

        var now = DateTime.UtcNow;
        var samples = new (string Title, string[] Entries)[]
        {
            ("sözlük", new[]
            {
                "herkesin her konuda yazabildiği, başlıklar ve entry'lerden oluşan ortak metin.",
                "kurallarını öğrenmeden yazılmaz. (bkz: sözlük kuralları)"
            }),
            ("sözlük kuralları", new[]
            {
                "başlıklar küçük harfle açılır, entry başlığın tanımı ya da başlıkla ilgili görüş olmalıdır.\n(bkz: `bkz`)"
            }),
            ("bkz", new[] { "bakınız'ın kısaltması. başka bir başlığa yönlendirmek için kullanılır." }),
            ("çaylak", new[] { "yeni kayıt olmuş, moderasyon onayıyla yazarlığa terfi edecek kullanıcı." }),
            ("soğan mimarisi", new[]
            {
                "katmanların içten dışa bağımlı olduğu mimari. merkezde domain (model), etrafında uygulama (bll), en dışta altyapı (dal) ve sunum (web) bulunur.\n(bkz: unit of work)"
            }),
        };

        foreach (var (title, entries) in samples)
        {
            var topic = new Topic
            {
                Title = title, Slug = slugs.CreateSlug(title), CreatedById = yazar.Id,
                CreatedAt = now, LastEntryAt = now, EntryCount = entries.Length
            };
            foreach (var content in entries)
                topic.Entries.Add(new Entry { AuthorId = yazar.Id, Content = content, CreatedAt = now });
            await uow.Topics.AddAsync(topic, ct);
        }

        await uow.ChatMessages.AddAsync(new ChatMessage { AuthorId = admin.Id, Body = "sohbete hoş geldiniz!", CreatedAt = now }, ct);
        await uow.SaveChangesAsync(ct);
    }

    private async Task<Author> CreateUserAsync(string nick, string email, string password, AuthorRole role, CancellationToken ct)
    {
        var author = new Author { Nick = nick, Role = role };
        await uow.Authors.AddAsync(author, ct);
        await uow.SaveChangesAsync(ct);

        var result = await users.CreateAsync(new AppUser { UserName = nick, Email = email, AuthorId = author.Id }, password);
        if (!result.Succeeded)
            throw new InvalidOperationException("Seed kullanıcısı oluşturulamadı: " + string.Join(", ", result.Errors.Select(e => e.Description)));
        return author;
    }
}
