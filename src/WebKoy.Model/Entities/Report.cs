using WebKoy.Core.Entities;
using WebKoy.Model.Enums;

namespace WebKoy.Model.Entities;

/// <summary>Bir site hakkında yapılan şikayet.</summary>
public class Report : BaseEntity<int>
{
    public int SiteId { get; set; }
    public Site Site { get; set; } = default!;
    public string? ReporterId { get; set; }
    public AppUser? Reporter { get; set; }
    public ReportReason Reason { get; set; }
    public string? Details { get; set; }
    public bool Resolved { get; set; }
}
