using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Model.Entities;

/// <summary>İletişim, danışman, ilan ve "mülkünü listele" formlarından gelen mesaj.</summary>
public class ContactMessage : BaseEntity, IHasTimestamps
{
    public MessageType Type { get; set; } = MessageType.Contact;
    [Required, StringLength(150)] public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(200)] public string Email { get; set; } = "";
    [StringLength(40)] public string? Phone { get; set; }
    [StringLength(4000)] public string? Message { get; set; }
    [StringLength(300)] public string? PropertyAddress { get; set; }

    public int? AgentId { get; set; }
    public Agent? Agent { get; set; }
    public int? ListingId { get; set; }
    public Listing? Listing { get; set; }

    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
