namespace WebKoy.Model.Entities;

/// <summary>Site ile etiket arasındaki çoka-çok ilişki.</summary>
public class SiteTag
{
    public int SiteId { get; set; }
    public Site Site { get; set; } = default!;
    public int TagId { get; set; }
    public Tag Tag { get; set; } = default!;
}
