namespace WebKoy.Web.Models.ViewModels;

public class EditFileViewModel
{
    public string Path { get; set; } = "";
    public string Content { get; set; } = "";
    /// <summary>Düzenleyicinin açıldığı sürüm; kaydederken çakışma kontrolü için gönderilir.</summary>
    public string? Sha1 { get; set; }
    public string SiteUrl { get; set; } = "";
    public string Language { get; set; } = "";
}
