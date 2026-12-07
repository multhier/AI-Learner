using Microsoft.EntityFrameworkCore;
using WebKoy.Bll.Repositories;
using WebKoy.Dal.Context;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Repositories;

public class SiteFileRepository(AppDbContext db) : EfRepository<SiteFile>(db), ISiteFileRepository
{
    /// <summary>Önce aynı Unit of Work içinde eklenmiş (henüz kaydedilmemiş) kayıtlara bakar.</summary>
    public async Task<SiteFile?> GetAsync(int siteId, string path) =>
        Set.Local.FirstOrDefault(f => f.SiteId == siteId && f.Path == path && Db.Entry(f).State != EntityState.Deleted)
        ?? await Set.FirstOrDefaultAsync(f => f.SiteId == siteId && f.Path == path);

    public Task<List<SiteFile>> ListByPrefixAsync(int siteId, string prefix) =>
        Set.Where(f => f.SiteId == siteId && f.Path.StartsWith(prefix)).ToListAsync();

    public Task<List<SiteFile>> ListAllAsync(int siteId) =>
        Set.AsNoTracking().Where(f => f.SiteId == siteId).OrderBy(f => f.Path).ToListAsync();

    public Task<List<SiteFile>> ListByPathsAsync(int siteId, IReadOnlyCollection<string> paths) =>
        Set.Where(f => f.SiteId == siteId && paths.Contains(f.Path)).ToListAsync();

    public Task<int> CountAsync(int siteId) => Set.CountAsync(f => f.SiteId == siteId);

    public Task<List<SiteFile>> FindServableAsync(int siteId, IReadOnlyCollection<string> paths) =>
        Set.AsNoTracking().Where(f => f.SiteId == siteId && !f.IsDirectory && paths.Contains(f.Path)).ToListAsync();
}
