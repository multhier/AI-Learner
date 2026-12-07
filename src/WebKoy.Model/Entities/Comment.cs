using WebKoy.Core.Entities;

namespace WebKoy.Model.Entities;

/// <summary>Site profiline bırakılan yorum.</summary>
public class Comment : BaseEntity<int>
{
    public int SiteId { get; set; }
    public Site Site { get; set; } = default!;
    public string AuthorId { get; set; } = default!;
    public AppUser Author { get; set; } = default!;
    public string Body { get; set; } = default!;
}
