using WebKoy.Core.Data;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Repositories;

public interface IFollowRepository : IRepository<Follow>
{
    Task<int> CountForSiteAsync(int siteId);
    Task<bool> ExistsAsync(string userId, int siteId);
    Task<List<Follow>> GetByUserAsync(string userId);
}
