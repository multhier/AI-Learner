using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebKoy.Bll.Abstractions;
using WebKoy.Bll.Options;
using WebKoy.Bll.Repositories;
using WebKoy.Dal.Context;
using WebKoy.Dal.Infrastructure;
using WebKoy.Dal.Seed;
using WebKoy.Dal.UnitOfWork;
using WebKoy.Model.Entities;

namespace WebKoy.Dal;

/// <summary>
/// Altyapı katmanının DI kaydı: EF Core (SQL Server), Identity, Unit of Work, dosya deposu, e-posta, CAPTCHA, sayaç.
/// Web katmanı Dal'ı YALNIZCA bu kayıt ve Identity için kullanır; iş akışları Bll arayüzleri üzerinden yürür.
/// </summary>
public static class DalServiceCollectionExtensions
{
    public static IServiceCollection AddDal(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<PlatformOptions>(config.GetSection(PlatformOptions.Section));
        services.Configure<SmtpOptions>(config.GetSection(SmtpOptions.Section));
        services.Configure<CaptchaOptions>(config.GetSection(CaptchaOptions.Section));
        services.Configure<SeedOptions>(config.GetSection(SeedOptions.Section));
        var platform = config.GetSection(PlatformOptions.Section).Get<PlatformOptions>() ?? new PlatformOptions();

        var connectionString = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("ConnectionStrings:Default ayarı eksik.");
        services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString, sql =>
        {
            sql.EnableRetryOnFailure();
            sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
        }));

        services.AddIdentity<AppUser, IdentityRole>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.SignIn.RequireConfirmedEmail = platform.RequireConfirmedEmail;
                o.Password.RequiredLength = 8;
                o.Password.RequireNonAlphanumeric = false;
                o.Password.RequireUppercase = false;
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IAppUnitOfWork, AppUnitOfWork>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();
        services.AddTransient<IEmailSender, EmailSender>();
        services.AddHttpClient<ICaptchaVerifier, CaptchaVerifier>(c => c.Timeout = TimeSpan.FromSeconds(10));
        services.AddSingleton<HitCounter>();
        services.AddSingleton<IHitCounter>(sp => sp.GetRequiredService<HitCounter>());
        services.AddHostedService(sp => sp.GetRequiredService<HitCounter>());
        return services;
    }

    /// <summary>Veritabanını oluşturur/günceller ve başlangıç verisini ekler.</summary>
    public static Task InitializeDatabaseAsync(this IServiceProvider services) => DbInitializer.InitializeAsync(services);
}
