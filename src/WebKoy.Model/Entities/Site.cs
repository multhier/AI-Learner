using WebKoy.Core.Entities;

namespace WebKoy.Model.Entities;

/// <summary>Bir kullanıcının yayınladığı statik site. <see cref="Name"/> aynı zamanda alt alan adıdır.</summary>
public class Site : BaseEntity<int>
{
    public string OwnerId { get; set; } = default!;
    public AppUser Owner { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string? Title { get; set; }
    public string? Description { get; set; }

    /// <summary>Tekil ziyaretçi sayısı (IP başına günde bir).</summary>
    public long Views { get; set; }

    /// <summary>Sunulan tüm dosya istekleri.</summary>
    public long Hits { get; set; }

    public long StorageBytes { get; set; }

    /// <summary>API anahtarının SHA-256 özeti; anahtarın kendisi saklanmaz.</summary>
    public string? ApiKeyHash { get; set; }
    public DateTime? ApiKeyCreatedAt { get; set; }

    public bool IsBanned { get; set; }
    public string? BanReason { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<SiteFile> Files { get; set; } = new List<SiteFile>();
    public ICollection<SiteTag> Tags { get; set; } = new List<SiteTag>();
    public ICollection<Follow> Followers { get; set; } = new List<Follow>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
