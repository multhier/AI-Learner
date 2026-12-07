using WebKoy.Core.Entities;

namespace WebKoy.Model.Entities;

/// <summary>Dosya veya klasör meta verisi. İçerik dosya deposunda durur, veritabanında değil.</summary>
public class SiteFile : BaseEntity<int>
{
    public int SiteId { get; set; }
    public Site Site { get; set; } = default!;

    /// <summary>Normalleştirilmiş göreli yol, ör. "img/logo.png".</summary>
    public string Path { get; set; } = default!;
    public bool IsDirectory { get; set; }
    public long Size { get; set; }

    /// <summary>İçeriğin SHA-1 özeti (küçük harf hex); klasörlerde null.</summary>
    public string? Sha1 { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
