namespace WebKoy.Bll.Abstractions;

/// <summary>Dosya içeriklerinin saklandığı yer (yerel disk, S3, Azure Blob...). Uygulaması Dal katmanındadır.</summary>
public interface IFileStorage
{
    /// <summary>İçeriği yazar ve SHA-1 özetini (küçük harf hex) döner.</summary>
    Task<string> WriteAsync(int siteId, string path, Stream content, CancellationToken ct = default);
    Stream? OpenRead(int siteId, string path);
    void Delete(int siteId, string path);
    void Move(int siteId, string from, string to);
    void DeleteSite(int siteId);
}
