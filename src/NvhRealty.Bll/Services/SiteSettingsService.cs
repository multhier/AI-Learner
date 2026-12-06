using Microsoft.Extensions.Caching.Memory;
using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Bll.UnitOfWork;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Services;

/// <summary>Site ayarlarını veritabanından okur ve 10 dakika önbellekte tutar.</summary>
public sealed class SiteSettingsService : ISiteSettingsService
{
    private const string CacheKey = "site-settings";
    private readonly IAppUnitOfWork _uow;
    private readonly IMemoryCache _cache;

    public SiteSettingsService(IAppUnitOfWork uow, IMemoryCache cache)
    {
        _uow = uow;
        _cache = cache;
    }

    public async Task<IReadOnlyDictionary<string, string>> GetAllAsync(CancellationToken ct = default)
    {
        if (_cache.TryGetValue(CacheKey, out IReadOnlyDictionary<string, string>? cached) && cached is not null)
            return cached;

        var merged = new Dictionary<string, string>(SiteSettingKeys.Defaults);
        foreach (var s in await _uow.Repository<SiteSetting>().GetAllAsync(ct))
            merged[s.Key] = s.Value ?? "";

        _cache.Set(CacheKey, (IReadOnlyDictionary<string, string>)merged, TimeSpan.FromMinutes(10));
        return merged;
    }

    public async Task<string> GetAsync(string key, CancellationToken ct = default) =>
        (await GetAllAsync(ct)).TryGetValue(key, out var v) ? v : "";

    public async Task SaveAsync(IReadOnlyDictionary<string, string?> values, CancellationToken ct = default)
    {
        var repo = _uow.Repository<SiteSetting>();
        foreach (var key in SiteSettingKeys.Defaults.Keys)
        {
            if (!values.TryGetValue(key, out var value)) continue;
            var entity = await repo.FirstOrDefaultAsync(s => s.Key == key, ct);
            if (entity is null) await repo.AddAsync(new SiteSetting { Key = key, Value = value }, ct);
            else entity.Value = value;
        }
        await _uow.SaveChangesAsync(ct);
        _cache.Remove(CacheKey);
    }
}
