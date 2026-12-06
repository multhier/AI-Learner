using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NvhRealty.Bll.UnitOfWork;
using NvhRealty.Core.UnitOfWork;
using NvhRealty.Dal.Context;
using NvhRealty.Dal.Identity;
using NvhRealty.Dal.Interceptors;

namespace NvhRealty.Dal.DependencyInjection;

public static class DalServiceCollectionExtensions
{
    /// <summary>
    /// Altyapı kayıtları: SQL Server DbContext, Unit of Work ve ASP.NET Core Identity.
    /// Web katmanı Dal'ı yalnızca bu metot ve Identity tipleri için kullanır.
    /// </summary>
    public static IServiceCollection AddDal(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection bulunamadı.");

        services.AddScoped<TimestampInterceptor>();
        services.AddDbContext<AppDbContext>((sp, options) => options
            .UseSqlServer(connectionString, sql => sql
                .MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)
                .EnableRetryOnFailure(maxRetryCount: 5))
            .AddInterceptors(sp.GetRequiredService<TimestampInterceptor>()));

        services.AddScoped<IAppUnitOfWork, UnitOfWork.UnitOfWork>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<IAppUnitOfWork>());

        services.AddIdentity<ApplicationUser, IdentityRole>(o =>
            {
                o.Password.RequiredLength = 8;
                o.Password.RequireNonAlphanumeric = false;
                o.Password.RequireUppercase = false;
                o.User.RequireUniqueEmail = true;
                o.SignIn.RequireConfirmedAccount = false;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        return services;
    }
}
