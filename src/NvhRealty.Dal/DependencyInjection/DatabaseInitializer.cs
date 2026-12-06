using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NvhRealty.Dal.Context;
using NvhRealty.Dal.Seed;

namespace NvhRealty.Dal.DependencyInjection;

public static class DatabaseInitializer
{
    /// <summary>
    /// Veritabanı yoksa oluşturur, bekleyen migration'ları uygular ve demo verilerini ekler.
    /// Visual Studio'da F5'e basınca LocalDB üzerinde "NvhRealty" veritabanı bu metotla kurulur.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, IConfiguration configuration, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<AppDbContext>();
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");

        if (db.Database.IsRelational())
        {
            var pending = (await db.Database.GetPendingMigrationsAsync(ct)).ToList();
            if (pending.Count > 0) logger.LogInformation("Uygulanacak migration'lar: {Migrations}", string.Join(", ", pending));
            await db.Database.MigrateAsync(ct); // veritabanı yoksa CREATE DATABASE dahil
        }
        else
        {
            await db.Database.EnsureCreatedAsync(ct);
        }

        await DbSeeder.SeedAsync(sp, configuration, ct);
        logger.LogInformation("Veritabanı hazır.");
    }
}
