using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;

namespace NvhRealty.Model.Entities;

/// <summary>Müşteri yorumu. İsteğe bağlı olarak bir danışmana bağlanır.</summary>
public class Testimonial : BaseEntity
{
    [Display(Name = "Danışman")] public int? AgentId { get; set; }
    public Agent? Agent { get; set; }

    [Required(ErrorMessage = "Müşteri adı zorunludur."), StringLength(150), Display(Name = "Müşteri Adı")] public string ClientName { get; set; } = "";
    [StringLength(200), Display(Name = "Başlık")] public string? Headline { get; set; }
    [StringLength(120), Display(Name = "Semt / Konum")] public string? Location { get; set; }
    [Required(ErrorMessage = "Yorum zorunludur."), Display(Name = "Yorum")] public string Body { get; set; } = "";
    [Display(Name = "Tarih")] public DateTime Date { get; set; } = DateTime.UtcNow;
    [Display(Name = "Onaylı")] public bool IsApproved { get; set; }
}
