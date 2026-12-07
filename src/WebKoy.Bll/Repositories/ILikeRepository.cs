using WebKoy.Core.Data;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Repositories;

public interface ILikeRepository : IRepository<Like>
{
    Task<int> CountForSiteAsync(int siteId);
    Task<bool> ExistsAsync(string userId, int siteId);
    Task<List<Like>> GetByUserAsync(string userId);
}
