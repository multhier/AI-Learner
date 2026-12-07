using Microsoft.Extensions.DependencyInjection;
using WebKoy.Bll.Services;
using WebKoy.Bll.Services.Interfaces;

namespace WebKoy.Bll;

/// <summary>İş katmanı servislerinin DI kaydı. Her servis bir arayüz üzerinden çözülür (Dependency Inversion).</summary>
public static class BllServiceCollectionExtensions
{
    public static IServiceCollection AddBll(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddScoped<ISiteFileService, SiteFileService>();
        services.AddScoped<ISiteProvisioner, SiteProvisioner>();
        services.AddScoped<ITagService, TagService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ISiteService, SiteService>();
        services.AddScoped<ISocialService, SocialService>();
        services.AddScoped<IBrowseService, BrowseService>();
        services.AddScoped<IApiKeyService, ApiKeyService>();
        services.AddScoped<IModerationService, ModerationService>();
        services.AddScoped<ISiteHostingService, SiteHostingService>();
        services.AddScoped<IChatService, ChatService>();
        return services;
    }
}
