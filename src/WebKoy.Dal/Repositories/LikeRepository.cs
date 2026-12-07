using Microsoft.EntityFrameworkCore;
using WebKoy.Bll.Repositories;
using WebKoy.Dal.Context;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Repositories;

public class LikeRepository(AppDbContext db) : EfRepository<Like>(db), ILikeRepository
{
    public Task<int> CountForSiteAsync(int siteId) => Set.CountAsync(l => l.SiteId == siteId);
    public Task<bool> ExistsAsync(string userId, int siteId) => Set.AnyAsync(l => l.UserId == userId && l.SiteId == siteId);
    public Task<List<Like>> GetByUserAsync(string userId) => Set.Where(l => l.UserId == userId).ToListAsync();
}
