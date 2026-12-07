using WebKoy.Core.Data;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Repositories;

public interface ISiteFileRepository : IRepository<SiteFile>
{
    Task<SiteFile?> GetAsync(int siteId, string path);
    Task<List<SiteFile>> ListByPrefixAsync(int siteId, string prefix);
    Task<List<SiteFile>> ListAllAsync(int siteId);
    Task<List<SiteFile>> ListByPathsAsync(int siteId, IReadOnlyCollection<string> paths);
    Task<int> CountAsync(int siteId);

    /// <summary>Site sunarken kullanılır: izlenmeyen (AsNoTracking) ve yalnızca dosyalar.</summary>
    Task<List<SiteFile>> FindServableAsync(int siteId, IReadOnlyCollection<string> paths);
}
