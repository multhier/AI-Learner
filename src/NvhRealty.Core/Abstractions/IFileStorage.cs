namespace NvhRealty.Core.Abstractions;

/// <summary>
/// Dosya saklama soyutlaması. İş katmanı dosyanın diske mi, buluta mı yazıldığını bilmez (Dependency Inversion).
/// </summary>
public interface IFileStorage
{
    /// <returns>Kaydedilen dosyanın herkese açık adresi.</returns>
    Task<string> SaveAsync(Stream content, string fileName, string folder, CancellationToken ct = default);
}
