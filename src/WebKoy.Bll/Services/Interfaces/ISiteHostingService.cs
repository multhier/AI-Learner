using WebKoy.Bll.Dtos;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Services.Interfaces;

/// <summary>Kullanıcı sitelerini sunarken gereken okuma işlemleri ve sayaçlar.</summary>
public interface ISiteHostingService
{
    Task<SiteLookup?> FindSiteAsync(string name);
    void Invalidate(string name);
    Task<SiteFile?> ResolveFileAsync(int siteId, string requestPath);
    Task<SiteFile?> FindNotFoundPageAsync(int siteId);
    Stream? OpenRead(int siteId, string path);

    /// <summary>Aynı ziyaretçi (IP) bir siteyi günde bir kez sayılır. IP'nin kendisi saklanmaz.</summary>
    Task RecordViewAsync(int siteId, string? visitorIp);
    void RecordHit(int siteId);
}
