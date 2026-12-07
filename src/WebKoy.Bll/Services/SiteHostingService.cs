using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using WebKoy.Bll.Abstractions;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Repositories;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Model.Entities;
using WebKoy.Model.Rules;

namespace WebKoy.Bll.Services;

public class SiteHostingService(IAppUnitOfWork uow, IMemoryCache cache, IFileStorage storage, IHitCounter hits) : ISiteHostingService
{
    private static readonly byte[] Salt = RandomNumberGenerator.GetBytes(16);
    private static string CacheKey(string name) => "usersite:" + name;

    public async Task<SiteLookup?> FindSiteAsync(string name)
    {
        if (!SiteNameRules.IsValid(name)) return null;
        if (cache.TryGetValue(CacheKey(name), out SiteLookup? info)) return info;
        info = await uow.Sites.GetLookupAsync(name);
        cache.Set(CacheKey(name), info, new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30), Size = 1 });
        return info;
    }

    public void Invalidate(string name) => cache.Remove(CacheKey(name));

    public async Task<SiteFile?> ResolveFileAsync(int siteId, string requestPath)
    {
        var candidates = SitePath.ResolveCandidates(requestPath).ToList();
        var matches = await uow.SiteFiles.FindServableAsync(siteId, candidates);
        return candidates.Select(c => matches.FirstOrDefault(m => m.Path == c)).FirstOrDefault(m => m is not null);
    }

    public async Task<SiteFile?> FindNotFoundPageAsync(int siteId) =>
        (await uow.SiteFiles.FindServableAsync(siteId, ["not_found.html"])).FirstOrDefault();

    public Stream? OpenRead(int siteId, string path) => storage.OpenRead(siteId, path);

    public async Task RecordViewAsync(int siteId, string? visitorIp)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Salt.Concat(Encoding.UTF8.GetBytes($"{siteId}|{visitorIp ?? "unknown"}")).ToArray()))[..24];
        var key = "view:" + hash;
        if (cache.TryGetValue(key, out _)) return;
        cache.Set(key, true, new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1), Size = 1 });
        await uow.Sites.IncrementViewsAsync(siteId);
    }

    public void RecordHit(int siteId) => hits.Record(siteId);
}
