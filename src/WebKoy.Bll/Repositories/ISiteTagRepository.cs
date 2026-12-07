using WebKoy.Core.Data;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Repositories;

public interface ISiteTagRepository : IRepository<SiteTag>
{
    Task<List<SiteTag>> GetForSiteAsync(int siteId);
    Task<IReadOnlyList<string>> GetTagNamesAsync(int siteId);
}
