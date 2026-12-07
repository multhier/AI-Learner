namespace WebKoy.Bll.Dtos;

/// <summary>Yüklenecek bir dosya. Akış ancak doğrulama geçtikten sonra açılır.</summary>
public sealed record UploadItem(string FileName, long Length, Func<Stream> Open);

public sealed record UploadResult(int Written, int Unchanged)
{
    public int Total => Written + Unchanged;
}

/// <summary>Düzenleyicide açılan metin dosyası. <see cref="Sha1"/> çakışma tespiti için "temel sürüm"dür.</summary>
public sealed record TextFileDto(string Path, string Content, string? Sha1);

public sealed record SaveTextResult(string Path, string Sha1, long Size, long SiteStorageBytes, bool Changed);
