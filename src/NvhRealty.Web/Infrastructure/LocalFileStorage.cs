using NvhRealty.Core.Abstractions;

namespace NvhRealty.Web.Infrastructure;

/// <summary><see cref="IFileStorage"/> uygulaması: dosyaları wwwroot/uploads altına yazar.</summary>
public sealed class LocalFileStorage : IFileStorage
{
    private readonly IWebHostEnvironment _env;
    public LocalFileStorage(IWebHostEnvironment env) => _env = env;

    public async Task<string> SaveAsync(Stream content, string fileName, string folder, CancellationToken ct = default)
    {
        var safeFolder = string.Concat(folder.Where(char.IsLetterOrDigit));
        var dir = Path.Combine(_env.WebRootPath, "uploads", safeFolder);
        Directory.CreateDirectory(dir);
        var name = $"{Guid.NewGuid():N}{Path.GetExtension(fileName).ToLowerInvariant()}";
        await using (var stream = File.Create(Path.Combine(dir, name)))
            await content.CopyToAsync(stream, ct);
        return $"/uploads/{safeFolder}/{name}";
    }
}
