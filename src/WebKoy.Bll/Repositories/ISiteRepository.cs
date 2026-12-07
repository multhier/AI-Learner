using WebKoy.Core.Data;
using WebKoy.Core.Paging;
using WebKoy.Bll.Dtos;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Repositories;

public interface ISiteRepository : IRepository<Site>
{
    Task<Site?> GetByNameAsync(string name);
    Task<Site?> GetByOwnerAsync(string ownerId);
    Task<Site?> GetByApiKeyHashAsync(string apiKeyHash);
    Task<bool> NameExistsAsync(string name);

    /// <summary>Kullanıcı siteleri sunulurken her istekte kullanılır; izlenmeyen, hafif bir sorgudur.</summary>
    Task<SiteLookup?> GetLookupAsync(string name);

    Task<int> CountAsync(bool includeBanned);
    Task<int> CountBannedAsync();
    Task<IReadOnlyList<SiteCardDto>> GetRecentlyUpdatedAsync(int take);
    Task<PagedResult<SiteCardDto>> BrowseAsync(BrowseQuery query);

    /// <summary>Sayaçlar eşzamanlı isteklerde kaybolmasın diye veritabanında atomik olarak artırılır (hemen yazılır).</summary>
    Task IncrementViewsAsync(int siteId);
    Task IncrementHitsAsync(int siteId, long count);
}
