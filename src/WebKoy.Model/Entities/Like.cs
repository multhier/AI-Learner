namespace WebKoy.Model.Entities;

/// <summary>Bir kullanıcının bir siteyi beğenmesi.</summary>
public class Like
{
    public string UserId { get; set; } = default!;
    public AppUser User { get; set; } = default!;
    public int SiteId { get; set; }
    public Site Site { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
