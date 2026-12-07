using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WebKoy.Bll.Common;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Options;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Dal.Context;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Seed;

/// <summary>
/// Uygulama açılırken çalışır: veritabanı yoksa OLUŞTURUR ve tüm migration'ları uygular
/// (Visual Studio'da F5 → LocalDB'de "WebKoy" veritabanı kendiliğinden oluşur), ardından rolleri ve yönetici hesabını ekler.
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var config = sp.GetRequiredService<IConfiguration>();
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DbInitializer));
        var db = sp.GetRequiredService<AppDbContext>();

        if (config.GetValue("Database:MigrateOnStartup", true) && db.Database.IsRelational())
        {
            logger.LogInformation("Veritabanı kontrol ediliyor / oluşturuluyor...");
            await db.Database.MigrateAsync();
        }

        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roles.RoleExistsAsync(Roles.Admin))
            await roles.CreateAsync(new IdentityRole(Roles.Admin));

        var users = sp.GetRequiredService<UserManager<AppUser>>();
        await SeedAdminAsync(sp, users, logger);

        // Platform:AdminEmails listesindeki kayıtlı kullanıcılar yönetici yapılır.
        foreach (var email in sp.GetRequiredService<IOptions<PlatformOptions>>().Value.AdminEmails)
        {
            var user = await users.FindByEmailAsync(email);
            if (user is not null && !await users.IsInRoleAsync(user, Roles.Admin))
                await users.AddToRoleAsync(user, Roles.Admin);
        }
    }

    private static async Task SeedAdminAsync(IServiceProvider sp, UserManager<AppUser> users, ILogger logger)
    {
        var seed = sp.GetRequiredService<IOptions<SeedOptions>>().Value;
        if (string.IsNullOrWhiteSpace(seed.AdminEmail) || string.IsNullOrWhiteSpace(seed.AdminPassword)) return;

        var admin = await users.FindByEmailAsync(seed.AdminEmail);
        if (admin is null)
        {
            var result = await sp.GetRequiredService<IAccountService>()
                .RegisterAsync(new RegisterRequest(seed.AdminSiteName, seed.AdminEmail, seed.AdminPassword, "yonetim duyuru"));
            if (!result.Succeeded)
            {
                logger.LogWarning("Yönetici hesabı oluşturulamadı: {Errors}", string.Join("; ", result.Errors));
                return;
            }
            admin = result.User!;
            admin.EmailConfirmed = true;
            await users.UpdateAsync(admin);
            logger.LogInformation("Yönetici hesabı oluşturuldu: {Email} (site: {Site})", seed.AdminEmail, seed.AdminSiteName);
        }
        if (!await users.IsInRoleAsync(admin, Roles.Admin))
            await users.AddToRoleAsync(admin, Roles.Admin);
    }
}
