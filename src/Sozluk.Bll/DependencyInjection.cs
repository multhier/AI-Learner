using Microsoft.Extensions.DependencyInjection;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Common;
using Sozluk.Bll.Services;
using Sozluk.Core.Abstractions;

namespace Sozluk.Bll;

public static class DependencyInjection
{
    /// <summary>Uygulama (Bll) servislerini DI kabına ekler.</summary>
    public static IServiceCollection AddBll(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<ISlugGenerator, SlugGenerator>();

        services.AddScoped<ITopicService, TopicService>();
        services.AddScoped<IGundemService, GundemService>();
        services.AddScoped<ISearchService, SearchService>();
        services.AddScoped<IEntryService, EntryService>();
        services.AddScoped<IFeedService, FeedService>();
        services.AddScoped<IVoteService, VoteService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IAuthorService, AuthorService>();
        services.AddScoped<IModerationService, ModerationService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IChatService, ChatService>();
        return services;
    }
}
