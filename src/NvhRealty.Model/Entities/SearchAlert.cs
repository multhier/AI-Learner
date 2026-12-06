using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;

namespace NvhRealty.Model.Entities;

/// <summary>"Create Alert": ziyaretçinin kaydettiği arama.</summary>
public class SearchAlert : BaseEntity, IHasTimestamps
{
    [Required, EmailAddress, StringLength(200)] public string Email { get; set; } = "";
    [Required, StringLength(2000)] public string QueryString { get; set; } = "";
    [StringLength(450)] public string? UserId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
