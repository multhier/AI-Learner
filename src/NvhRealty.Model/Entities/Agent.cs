using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NvhRealty.Core.Entities;

namespace NvhRealty.Model.Entities;

/// <summary>Emlak danışmanı.</summary>
public class Agent : BaseEntity
{
    [Required(ErrorMessage = "Ad zorunludur."), StringLength(80), Display(Name = "Ad")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Soyad zorunludur."), StringLength(80), Display(Name = "Soyad")]
    public string LastName { get; set; } = "";

    [StringLength(120), Display(Name = "Ünvan")]
    public string? Title { get; set; }

    [EmailAddress, StringLength(200), Display(Name = "E-posta")]
    public string? Email { get; set; }

    [StringLength(40), Display(Name = "Telefon")]
    public string? Phone { get; set; }

    [Display(Name = "Biyografi (HTML)")]
    public string? Bio { get; set; }

    [StringLength(400), Display(Name = "Fotoğraf URL")]
    public string? PhotoUrl { get; set; }

    /// <summary>Virgülle ayrılmış diller, örn. "English, Russian".</summary>
    [StringLength(300), Display(Name = "Konuşulan Diller")]
    public string? Languages { get; set; }

    [Display(Name = "Yönetim Kadrosu")]
    public bool IsManagement { get; set; }

    [Display(Name = "Anasayfada Göster")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Sıra")]
    public int SortOrder { get; set; }

    [NotMapped]
    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
    public ICollection<Testimonial> Testimonials { get; set; } = new List<Testimonial>();
}
