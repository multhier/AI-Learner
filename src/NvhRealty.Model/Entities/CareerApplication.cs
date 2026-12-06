using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Model.Entities;

/// <summary>Kariyer sayfasındaki "Interview Application" başvurusu.</summary>
public class CareerApplication : BaseEntity, IHasTimestamps
{
    [Required, StringLength(80)] public string FirstName { get; set; } = "";
    [Required, StringLength(80)] public string LastName { get; set; } = "";
    [Required, EmailAddress, StringLength(200)] public string Email { get; set; } = "";
    [StringLength(40)] public string? Phone { get; set; }
    public LicenseStatus LicenseStatus { get; set; } = LicenseStatus.TakingCourse;
    [StringLength(4000)] public string? Message { get; set; }
    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
