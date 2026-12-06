using Microsoft.Extensions.DependencyInjection;
using NvhRealty.Bll.Services;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Core.Abstractions;

namespace NvhRealty.Bll.DependencyInjection;

public static class BllServiceCollectionExtensions
{
    /// <summary>İş katmanı servislerini kaydeder. Her servis arayüzü üzerinden çözülür (Dependency Inversion).</summary>
    public static IServiceCollection AddBll(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<ISlugGenerator, SlugGenerator>();
        services.AddSingleton<IVCardBuilder, VCardBuilder>();

        services.AddScoped<IListingService, ListingService>();
        services.AddScoped<IAgentService, AgentService>();
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<IContentPageService, ContentPageService>();
        services.AddScoped<ITestimonialService, TestimonialService>();
        services.AddScoped<IInquiryService, InquiryService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<ISiteSettingsService, SiteSettingsService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IChatService, ChatService>();
        return services;
    }
}
