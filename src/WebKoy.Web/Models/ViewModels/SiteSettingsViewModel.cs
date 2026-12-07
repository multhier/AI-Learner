using System.ComponentModel.DataAnnotations;

namespace WebKoy.Web.Models.ViewModels;

public class SiteSettingsViewModel
{
    [StringLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir.")]
    [Display(Name = "Site başlığı")]
    public string? Title { get; set; }

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Display(Name = "Etiketler (virgülle ayırın, en fazla 5)")]
    public string? Tags { get; set; }

    public string Name { get; set; } = "";
    public DateTime? ApiKeyCreatedAt { get; set; }
    /// <summary>Yalnızca oluşturulduğu istekte gösterilir.</summary>
    public string? NewApiKey { get; set; }
    public string ApiBaseUrl { get; set; } = "";
}
