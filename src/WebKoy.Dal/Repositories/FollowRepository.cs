using Microsoft.EntityFrameworkCore;
using WebKoy.Bll.Repositories;
using WebKoy.Dal.Context;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Repositories;

public class FollowRepository(AppDbContext db) : EfRepository<Follow>(db), IFollowRepository
{
    public Task<int> CountForSiteAsync(int siteId) => Set.CountAsync(f => f.SiteId == siteId);
    public Task<bool> ExistsAsync(string userId, int siteId) => Set.AnyAsync(f => f.UserId == userId && f.SiteId == siteId);
    public Task<List<Follow>> GetByUserAsync(string userId) => Set.Where(f => f.UserId == userId).ToListAsync();
}
