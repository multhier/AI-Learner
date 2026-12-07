using WebKoy.Bll.Dtos;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Services.Interfaces;

/// <summary>Dosya yöneticisinin iş kuralları: kota, dosya türü, klasör yapısı. Panel, API ve canlı düzenleyici aynı kuralları kullanır.</summary>
public interface ISiteFileService
{
    Task<List<SiteFile>> ListAsync(int siteId, string dir);
    Task<List<SiteFile>> ListAllAsync(int siteId);
    Task<SiteFile?> FindAsync(int siteId, string path);
    Task<UploadResult> UploadAsync(Site site, string dir, IReadOnlyList<UploadItem> items, CancellationToken ct = default);

    /// <summary>Metin dosyasını kaydeder. <paramref name="expectedSha1"/> verilirse ve dosya o sürümden
    /// farklıysa (başka biri değiştirmişse) "conflict" hatası fırlatılır.</summary>
    Task<SaveTextResult> SaveTextAsync(Site site, string path, string content, bool mustBeNew = false, string? expectedSha1 = null);

    Task<TextFileDto> ReadTextAsync(int siteId, string path);
    Task CreateFolderAsync(Site site, string path);
    Task DeleteAsync(Site site, string path);
    Task DeleteManyAsync(Site site, IReadOnlyList<string> paths);
    Task RenameAsync(Site site, string from, string to);
    Stream? OpenRead(int siteId, string path);
    Task<IReadOnlyDictionary<string, bool>> CompareHashesAsync(int siteId, IEnumerable<KeyValuePair<string, string?>> pathToSha1);
}
