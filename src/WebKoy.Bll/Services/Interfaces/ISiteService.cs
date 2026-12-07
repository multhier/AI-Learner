using WebKoy.Bll.Dtos;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Services.Interfaces;

public interface ISiteService
{
    Task<Site?> GetByOwnerAsync(string ownerId);
    Task<Site?> GetByNameAsync(string name);
    Task<Site> GetRequiredByOwnerAsync(string ownerId);
    Task<SiteSettingsDto> GetSettingsAsync(string ownerId);
    Task UpdateSettingsAsync(string ownerId, string? title, string? description, string? tags);
    Task<SiteProfileDto?> GetProfileAsync(string name, string? viewerId, bool viewerIsAdmin);
    Task<SiteInfoDto?> GetInfoAsync(Site site);
    string SiteUrl(string siteName, string? path = null);
}
