using System.Security.Cryptography;
using System.Text;
using WebKoy.Bll.Repositories;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Services;

public class ApiKeyService(IAppUnitOfWork uow, ISiteService sites) : IApiKeyService
{
    public const string Prefix = "wk_";

    public static string Hash(string key) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key))).ToLowerInvariant();

    public async Task<string> RegenerateAsync(string ownerId)
    {
        var site = await sites.GetRequiredByOwnerAsync(ownerId);
        var key = Prefix + Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLowerInvariant();
        site.ApiKeyHash = Hash(key);
        site.ApiKeyCreatedAt = DateTime.UtcNow;
        await uow.SaveChangesAsync();
        return key;
    }

    public async Task RevokeAsync(string ownerId)
    {
        var site = await sites.GetRequiredByOwnerAsync(ownerId);
        site.ApiKeyHash = null;
        site.ApiKeyCreatedAt = null;
        await uow.SaveChangesAsync();
    }

    public async Task<Site?> FindSiteAsync(string? key)
    {
        if (string.IsNullOrWhiteSpace(key) || !key.StartsWith(Prefix) || key.Length > 100) return null;
        return await uow.Sites.GetByApiKeyHashAsync(Hash(key.Trim()));
    }
}
