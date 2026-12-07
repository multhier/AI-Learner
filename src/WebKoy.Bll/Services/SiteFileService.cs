using System.Text;
using Microsoft.Extensions.Options;
using WebKoy.Bll.Abstractions;
using WebKoy.Bll.Common;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Options;
using WebKoy.Bll.Repositories;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Core.Exceptions;
using WebKoy.Model.Entities;
using WebKoy.Model.Rules;

namespace WebKoy.Bll.Services;

public class SiteFileService(IAppUnitOfWork uow, IFileStorage storage, IOptions<PlatformOptions> options) : ISiteFileService
{
    private readonly PlatformOptions _opt = options.Value;

    public static string RequirePath(string? input, bool allowRoot = false)
    {
        var p = SitePath.Normalize(input);
        if (p is null) throw new BusinessException("Geçersiz dosya yolu. Harf, rakam, - _ . ~ ( ) [ ] ve boşluk kullanabilirsiniz.", "invalid_path");
        if (!allowRoot && p.Length == 0) throw new BusinessException("Dosya yolu boş olamaz.", "missing_path");
        return p;
    }

    public async Task<List<SiteFile>> ListAsync(int siteId, string dir)
    {
        var items = await uow.SiteFiles.ListByPrefixAsync(siteId, dir.Length == 0 ? "" : dir + "/");
        return items
            .Where(f => SitePath.Parent(f.Path) == dir)
            .OrderByDescending(f => f.IsDirectory)
            .ThenBy(f => f.Path, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public Task<List<SiteFile>> ListAllAsync(int siteId) => uow.SiteFiles.ListAllAsync(siteId);

    public Task<SiteFile?> FindAsync(int siteId, string path) => uow.SiteFiles.GetAsync(siteId, path);

    public Stream? OpenRead(int siteId, string path) => storage.OpenRead(siteId, path);

    public async Task<UploadResult> UploadAsync(Site site, string dir, IReadOnlyList<UploadItem> items, CancellationToken ct = default)
    {
        dir = RequirePath(dir, allowRoot: true);
        if (items.Count == 0) throw new BusinessException("Yüklenecek dosya seçilmedi.", "missing_files");

        // Önce hepsini doğrula: kısmi yükleme yerine ya hep ya hiç.
        var planned = new List<(string Path, UploadItem Item)>();
        foreach (var item in items)
        {
            var path = RequirePath(SitePath.Combine(dir, item.FileName));
            if (!FileTypePolicy.IsAllowed(path))
                throw new BusinessException($"'{SitePath.FileName(path)}' türündeki dosyalara izin verilmiyor.", "invalid_file_type");
            if (item.Length > _opt.MaxFileBytes)
                throw new BusinessException($"'{SitePath.FileName(path)}' çok büyük (en fazla {Format.Bytes(_opt.MaxFileBytes)}).", "too_large");
            if (planned.Any(p => p.Path == path))
                throw new BusinessException($"'{path}' aynı istekte iki kez gönderildi.", "duplicate_path");
            planned.Add((path, item));
        }
        if (planned.Sum(p => p.Item.Length) > _opt.MaxRequestBytes)
            throw new BusinessException($"Bir yükleme isteği en fazla {Format.Bytes(_opt.MaxRequestBytes)} olabilir.", "too_large");

        var existing = (await uow.SiteFiles.ListByPathsAsync(site.Id, planned.Select(p => p.Path).ToList()))
            .ToDictionary(f => f.Path);
        if (existing.Values.Any(f => f.IsDirectory))
            throw new BusinessException("Aynı adda bir klasör zaten var.", "directory_exists");

        var delta = planned.Sum(p => p.Item.Length - (existing.TryGetValue(p.Path, out var e) ? e.Size : 0));
        EnsureQuota(site, delta);
        await EnsureFileCountAsync(site.Id, planned.Count(p => !existing.ContainsKey(p.Path)));

        var createdDirs = new HashSet<string>();
        int written = 0, unchanged = 0;
        foreach (var (path, item) in planned)
        {
            await EnsureParentDirectoriesAsync(site.Id, path, createdDirs);
            await using var stream = item.Open();
            var sha1 = await storage.WriteAsync(site.Id, path, stream, ct);
            if (existing.TryGetValue(path, out var f) && f.Sha1 == sha1 && f.Size == item.Length)
            {
                unchanged++; // İçerik aynı: "son güncellenen" sıralamasını oynatma.
                continue;
            }
            await UpsertAsync(site.Id, path, item.Length, sha1, existing);
            written++;
        }

        site.StorageBytes += delta;
        if (written > 0) site.UpdatedAt = DateTime.UtcNow;
        await uow.SaveChangesAsync(ct);
        return new UploadResult(written, unchanged);
    }

    public async Task<SaveTextResult> SaveTextAsync(Site site, string path, string content, bool mustBeNew = false, string? expectedSha1 = null)
    {
        path = RequirePath(path);
        if (!FileTypePolicy.IsEditableText(path))
            throw new BusinessException("Bu dosya türü metin olarak düzenlenemez.", "invalid_file_type");

        var bytes = Encoding.UTF8.GetBytes(content.Replace("\r\n", "\n"));
        if (bytes.Length > _opt.MaxEditableTextBytes)
            throw new BusinessException($"Metin dosyası en fazla {Format.Bytes(_opt.MaxEditableTextBytes)} olabilir.", "too_large");

        var existing = await FindAsync(site.Id, path);
        if (existing is { IsDirectory: true }) throw new BusinessException("Bu adda bir klasör var.", "directory_exists");
        if (existing is not null && mustBeNew) throw new BusinessException("Bu adda bir dosya zaten var.", "file_exists");
        if (expectedSha1 is not null && existing is not null && !string.Equals(existing.Sha1, expectedSha1, StringComparison.OrdinalIgnoreCase))
            throw new BusinessException("Dosya siz düzenlerken başka bir sekmede/oturumda değiştirildi.", "conflict");

        var delta = bytes.Length - (existing?.Size ?? 0);
        EnsureQuota(site, delta);
        if (existing is null) await EnsureFileCountAsync(site.Id, 1);

        await EnsureParentDirectoriesAsync(site.Id, path, new HashSet<string>());
        var sha1 = await storage.WriteAsync(site.Id, path, new MemoryStream(bytes));
        if (existing is not null && existing.Sha1 == sha1)
            return new SaveTextResult(path, sha1, bytes.Length, site.StorageBytes, Changed: false);

        if (existing is null)
            await uow.SiteFiles.AddAsync(new SiteFile { SiteId = site.Id, Path = path, Size = bytes.Length, Sha1 = sha1 });
        else
        {
            existing.Size = bytes.Length;
            existing.Sha1 = sha1;
            existing.UpdatedAt = DateTime.UtcNow;
        }

        site.StorageBytes += delta;
        site.UpdatedAt = DateTime.UtcNow;
        await uow.SaveChangesAsync();
        return new SaveTextResult(path, sha1, bytes.Length, site.StorageBytes, Changed: true);
    }

    public async Task<TextFileDto> ReadTextAsync(int siteId, string path)
    {
        path = RequirePath(path);
        var file = await FindAsync(siteId, path);
        if (file is null || file.IsDirectory) throw new BusinessException("Dosya bulunamadı.", "missing_file");
        if (!FileTypePolicy.IsEditableText(path)) throw new BusinessException("Bu dosya metin olarak düzenlenemez.", "invalid_file_type");
        if (file.Size > _opt.MaxEditableTextBytes) throw new BusinessException("Dosya düzenleyicide açılamayacak kadar büyük.", "too_large");

        await using var s = storage.OpenRead(siteId, path) ?? throw new BusinessException("Dosya içeriği bulunamadı.", "missing_file");
        using var reader = new StreamReader(s, Encoding.UTF8);
        return new TextFileDto(path, await reader.ReadToEndAsync(), file.Sha1);
    }

    public async Task CreateFolderAsync(Site site, string path)
    {
        path = RequirePath(path);
        if (await FindAsync(site.Id, path) is not null) throw new BusinessException("Bu adda bir dosya veya klasör zaten var.", "file_exists");
        if (SitePath.Extension(path) is "html" or "htm") throw new BusinessException("Klasör adı .html veya .htm ile bitemez.", "invalid_path");
        await EnsureFileCountAsync(site.Id, 1);
        await EnsureParentDirectoriesAsync(site.Id, path, new HashSet<string>());
        await uow.SiteFiles.AddAsync(new SiteFile { SiteId = site.Id, Path = path, IsDirectory = true });
        await uow.SaveChangesAsync();
    }

    public Task DeleteAsync(Site site, string path) => DeleteManyAsync(site, [path]);

    /// <summary>Tüm yollar önce doğrulanır; biri geçersizse hiçbir şey silinmez.</summary>
    public async Task DeleteManyAsync(Site site, IReadOnlyList<string> inputPaths)
    {
        if (inputPaths.Count == 0) throw new BusinessException("Silinecek dosya belirtilmedi.", "missing_filenames");

        var targets = new List<SiteFile>();
        foreach (var input in inputPaths)
        {
            var path = RequirePath(input);
            if (path == "index.html") throw new BusinessException("Ana sayfa (index.html) silinemez; içeriğini düzenleyebilirsiniz.", "cannot_delete_index");
            targets.Add(await FindAsync(site.Id, path) ?? throw new BusinessException($"'{path}' bulunamadı.", "missing_file"));
        }

        var affected = new Dictionary<int, SiteFile>();
        foreach (var t in targets)
        {
            affected[t.Id] = t;
            if (!t.IsDirectory) continue;
            foreach (var c in await uow.SiteFiles.ListByPrefixAsync(site.Id, t.Path + "/"))
                affected[c.Id] = c;
        }

        uow.SiteFiles.RemoveRange(affected.Values);
        site.StorageBytes = Math.Max(0, site.StorageBytes - affected.Values.Sum(f => f.Size));
        site.UpdatedAt = DateTime.UtcNow;
        await uow.SaveChangesAsync();
        foreach (var t in targets) storage.Delete(site.Id, t.Path);
    }

    /// <summary>Neocities ile aynı kurallar: hedefin üst klasörü var olmalı, üzerine yazılmaz,
    /// index.html taşınmaz, klasör kendi içine taşınmaz ve .html/.htm adı alamaz.</summary>
    public async Task RenameAsync(Site site, string from, string to)
    {
        from = RequirePath(from);
        to = RequirePath(to);
        if (from == to) return;
        if (from == "index.html") throw new BusinessException("Ana sayfa (index.html) yeniden adlandırılamaz.", "cannot_rename_index");

        var source = await FindAsync(site.Id, from) ?? throw new BusinessException("Dosya bulunamadı.", "missing_file");
        if (source.IsDirectory)
        {
            if (to.StartsWith(from + "/")) throw new BusinessException("Klasör kendi içine taşınamaz.", "invalid_path");
            if (SitePath.Extension(to) is "html" or "htm") throw new BusinessException("Klasör adı .html veya .htm ile bitemez.", "invalid_path");
        }
        else if (!FileTypePolicy.IsAllowed(to))
            throw new BusinessException("Bu dosya uzantısına izin verilmiyor.", "invalid_file_type");

        if (await FindAsync(site.Id, to) is not null) throw new BusinessException("Hedefte aynı adda bir dosya var.", "file_exists");
        var parent = SitePath.Parent(to);
        if (parent.Length > 0 && await FindAsync(site.Id, parent) is not { IsDirectory: true })
            throw new BusinessException($"Hedef klasör '{parent}' yok; önce klasörü oluşturun.", "missing_directory");

        storage.Move(site.Id, from, to);

        source.Path = to;
        source.UpdatedAt = DateTime.UtcNow;
        if (source.IsDirectory)
        {
            var prefix = from + "/";
            foreach (var c in await uow.SiteFiles.ListByPrefixAsync(site.Id, prefix))
                c.Path = to + "/" + c.Path[prefix.Length..];
        }
        site.UpdatedAt = DateTime.UtcNow;
        await uow.SaveChangesAsync();
    }

    public async Task<IReadOnlyDictionary<string, bool>> CompareHashesAsync(int siteId, IEnumerable<KeyValuePair<string, string?>> pathToSha1)
    {
        var lookup = (await ListAllAsync(siteId)).Where(f => !f.IsDirectory).ToDictionary(f => f.Path, f => f.Sha1);
        var result = new Dictionary<string, bool>();
        foreach (var (rawPath, sha1) in pathToSha1)
        {
            var p = SitePath.Normalize(rawPath);
            result[rawPath] = p is not null && lookup.TryGetValue(p, out var actual)
                && string.Equals(actual, sha1?.Trim(), StringComparison.OrdinalIgnoreCase);
        }
        return result;
    }

    private void EnsureQuota(Site site, long delta)
    {
        if (delta > 0 && site.StorageBytes + delta > _opt.QuotaBytes)
            throw new BusinessException($"Depolama kotanız doluyor. Kalan: {Format.Bytes(Math.Max(0, _opt.QuotaBytes - site.StorageBytes))}.", "too_large");
    }

    private async Task EnsureFileCountAsync(int siteId, int adding)
    {
        if (adding <= 0) return;
        if (await uow.SiteFiles.CountAsync(siteId) + adding > _opt.MaxFilesPerSite)
            throw new BusinessException($"Bir sitede en fazla {_opt.MaxFilesPerSite} dosya olabilir.", "too_many_files");
    }

    /// <summary>Eksik üst klasör kayıtlarını ekler. <paramref name="createdInThisOperation"/> henüz kaydedilmemiş
    /// (aynı işlemde eklenen) klasörleri tekrar eklememek içindir.</summary>
    private async Task EnsureParentDirectoriesAsync(int siteId, string path, HashSet<string> createdInThisOperation)
    {
        foreach (var dir in SitePath.Ancestors(path))
        {
            if (createdInThisOperation.Contains(dir)) continue;
            var entry = await FindAsync(siteId, dir);
            if (entry is null)
            {
                await uow.SiteFiles.AddAsync(new SiteFile { SiteId = siteId, Path = dir, IsDirectory = true });
                createdInThisOperation.Add(dir);
            }
            else if (!entry.IsDirectory)
                throw new BusinessException($"'{dir}' bir dosya; içine dosya konamaz.", "file_exists");
        }
    }

    private async Task UpsertAsync(int siteId, string path, long size, string sha1, Dictionary<string, SiteFile> existing)
    {
        if (existing.TryGetValue(path, out var f))
        {
            f.Size = size;
            f.Sha1 = sha1;
            f.UpdatedAt = DateTime.UtcNow;
            return;
        }
        f = new SiteFile { SiteId = siteId, Path = path, Size = size, Sha1 = sha1 };
        await uow.SiteFiles.AddAsync(f);
        existing[path] = f;
    }
}
