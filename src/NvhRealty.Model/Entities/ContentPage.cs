using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;

namespace NvhRealty.Model.Entities;

/// <summary>CMS sayfası. Orijinal adres: index.cfm?page=content&amp;cms=about.</summary>
public class ContentPage : BaseEntity, IHasTimestamps
{
    [Required(ErrorMessage = "Kısa ad zorunludur."), StringLength(100), Display(Name = "Kısa Ad (slug)")] public string Slug { get; set; } = "";
    [Required(ErrorMessage = "Başlık zorunludur."), StringLength(200), Display(Name = "Başlık")] public string Title { get; set; } = "";
    [Display(Name = "İçerik (HTML)")] public string Body { get; set; } = "";
    [StringLength(400), Display(Name = "Video URL")] public string? VideoUrl { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
