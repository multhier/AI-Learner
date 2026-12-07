using WebKoy.Model.Entities;

namespace WebKoy.Bll.Services.Interfaces;

/// <summary>Site başına bir API anahtarı. Veritabanında yalnızca SHA-256 özeti tutulur.</summary>
public interface IApiKeyService
{
    Task<string> RegenerateAsync(string ownerId);
    Task RevokeAsync(string ownerId);
    Task<Site?> FindSiteAsync(string? key);
}
