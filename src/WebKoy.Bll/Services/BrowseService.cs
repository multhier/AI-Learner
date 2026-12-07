using Microsoft.Extensions.Options;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Options;
using WebKoy.Bll.Repositories;
using WebKoy.Bll.Services.Interfaces;

namespace WebKoy.Bll.Services;

public class BrowseService(IAppUnitOfWork uow, IOptions<PlatformOptions> options) : IBrowseService
{
    public const int PageSize = 24;

    public async Task<HomeDto> GetHomeAsync()
    {
        var recent = await uow.Sites.GetRecentlyUpdatedAsync(8);
        return new HomeDto(WithUrls(recent), await uow.Sites.CountAsync(includeBanned: false));
    }

    public async Task<BrowseResultDto> BrowseAsync(string? sort, string? tag, string? search, int page)
    {
        var query = new BrowseQuery(
            BrowseSorts.Normalize(sort),
            string.IsNullOrWhiteSpace(tag) ? null : tag.Trim().ToLowerInvariant(),
            string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
            Math.Max(1, page),
            PageSize);

        var result = await uow.Sites.BrowseAsync(query);
        WithUrls(result.Items);
        return new BrowseResultDto(result, query, await uow.Tags.GetPopularNamesAsync(20));
    }

    private IReadOnlyList<SiteCardDto> WithUrls(IReadOnlyList<SiteCardDto> cards)
    {
        foreach (var c in cards) c.Url = options.Value.SiteUrl(c.Name);
        return cards;
    }
}
