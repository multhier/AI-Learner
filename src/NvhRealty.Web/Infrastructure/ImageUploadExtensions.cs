using NvhRealty.Core.Abstractions;

namespace NvhRealty.Web.Infrastructure;

/// <summary>Yönetim panelindeki görsel yüklemelerinin doğrulaması (tür ve boyut).</summary>
public static class ImageUploadExtensions
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
    private const long MaxBytes = 8 * 1024 * 1024;

    /// <exception cref="InvalidOperationException">Dosya türü ya da boyutu uygun değilse.</exception>
    public static async Task<string?> SaveImageAsync(this IFileStorage storage, IFormFile? file, string folder, CancellationToken ct = default)
    {
        if (file is null || file.Length == 0) return null;
        if (!AllowedExtensions.Contains(Path.GetExtension(file.FileName)))
            throw new InvalidOperationException("Yalnızca JPG, PNG, WEBP veya GIF yükleyebilirsiniz.");
        if (file.Length > MaxBytes) throw new InvalidOperationException("Dosya 8 MB'tan büyük olamaz.");
        await using var stream = file.OpenReadStream();
        return await storage.SaveAsync(stream, file.FileName, folder, ct);
    }
}
