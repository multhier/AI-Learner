using Microsoft.EntityFrameworkCore;
using WebKoy.Bll.Repositories;
using WebKoy.Dal.Context;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Repositories;

public class SiteTagRepository(AppDbContext db) : EfRepository<SiteTag>(db), ISiteTagRepository
{
    public Task<List<SiteTag>> GetForSiteAsync(int siteId) => Set.Where(st => st.SiteId == siteId).ToListAsync();

    public async Task<IReadOnlyList<string>> GetTagNamesAsync(int siteId) =>
        await Set.Where(st => st.SiteId == siteId).Select(st => st.Tag.Name).OrderBy(n => n).ToListAsync();
}
