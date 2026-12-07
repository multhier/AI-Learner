using WebKoy.Model.Entities;

namespace WebKoy.Web.Models.ViewModels;

public class DashboardViewModel
{
    public Site Site { get; set; } = default!;
    public string Dir { get; set; } = "";
    public List<SiteFile> Items { get; set; } = new();
    public long QuotaBytes { get; set; }
    public long MaxFileBytes { get; set; }
    public string SiteUrl { get; set; } = "";

    public IEnumerable<(string Name, string Path)> Breadcrumbs
    {
        get
        {
            if (Dir.Length == 0) yield break;
            var parts = Dir.Split('/');
            for (var i = 0; i < parts.Length; i++)
                yield return (parts[i], string.Join('/', parts[..(i + 1)]));
        }
    }

    public int UsagePercent => QuotaBytes == 0 ? 0 : (int)Math.Min(100, Site.StorageBytes * 100 / QuotaBytes);
}
