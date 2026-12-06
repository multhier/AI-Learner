using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Infrastructure;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Dal.Context;
using Sozluk.Dal.Identity;
using Sozluk.Dal.Seed;
using Sozluk.Dal.UnitOfWork;

namespace Sozluk.Dal;

public static class DependencyInjection
{
    /// <summary>
    /// Altyapıyı (EF Core, Unit of Work, Identity) DI kabına ekler.
    /// Database:Provider = SqlServer (varsayılan) | Sqlite.
    /// </summary>
    public static IServiceCollection AddDal(this IServiceCollection services, IConfiguration config)
    {
        var provider = config["Database:Provider"] ?? "SqlServer";
        services.AddDbContext<SozlukDbContext>(o =>
        {
            if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
                o.UseSqlite(config.GetConnectionString("Sqlite") ?? "Data Source=sozluk.db");
            else
                o.UseSqlServer(config.GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection tanımlı değil"));
        });

        services.AddScoped<ISozlukUnitOfWork, SozlukUnitOfWork>();
        services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();

        services.AddIdentity<AppUser, AppRole>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.User.AllowedUserNameCharacters = ""; // nick'te boşluk ve Türkçe karakter olabilir
                o.Password.RequiredLength = 6;
                o.Password.RequireDigit = false;
                o.Password.RequireUppercase = false;
                o.Password.RequireNonAlphanumeric = false;
                o.Lockout.MaxFailedAccessAttempts = 10;
            })
            .AddEntityFrameworkStores<SozlukDbContext>()
            .AddErrorDescriber<TurkishIdentityErrorDescriber>()
            .AddClaimsPrincipalFactory<AppClaimsPrincipalFactory>()
            .AddDefaultTokenProviders();

        // Rol değişiklikleri en geç 1 dakika içinde oturum claim'lerine yansısın.
        services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(1));

        services.AddScoped<IAuthService, IdentityAuthService>();
        services.AddScoped<ISessionInvalidator, SecurityStampSessionInvalidator>();
        return services;
    }
}
