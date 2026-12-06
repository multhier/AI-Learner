namespace NvhRealty.Bll.Services.Interfaces;

public interface ISiteSettingsService
{
    Task<IReadOnlyDictionary<string, string>> GetAllAsync(CancellationToken ct = default);
    Task<string> GetAsync(string key, CancellationToken ct = default);
    Task SaveAsync(IReadOnlyDictionary<string, string?> values, CancellationToken ct = default);
}
