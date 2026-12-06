using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Model.Entities;

/// <summary>Blog yazısı ("Helpful Hints") veya haber.</summary>
public class Post : BaseEntity, IHasTimestamps
{
    [Display(Name = "Kategori")] public PostCategory Category { get; set; } = PostCategory.Blog;
    [Required(ErrorMessage = "Başlık zorunludur."), StringLength(250), Display(Name = "Başlık")] public string Title { get; set; } = "";
    [StringLength(250), Display(Name = "Kısa Ad (slug)")] public string Slug { get; set; } = "";
    [StringLength(150), Display(Name = "Yazar")] public string? Author { get; set; }
    [Display(Name = "Yayın Tarihi")] public DateTime PublishedOn { get; set; } = DateTime.UtcNow;
    [StringLength(600), Display(Name = "Özet")] public string? Summary { get; set; }
    [Display(Name = "İçerik (HTML)")] public string Body { get; set; } = "";
    [StringLength(400), Display(Name = "Kapak Görseli URL")] public string? ImageUrl { get; set; }
    [Display(Name = "Yayında")] public bool IsPublished { get; set; } = true;

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
