using System.ComponentModel.DataAnnotations;

namespace NvhRealty.Model.Enums;

/// <summary>Kariyer başvurusundaki emlak lisansı durumu.</summary>
public enum LicenseStatus
{
    [Display(Name = "Kursa Devam Ediyor")] TakingCourse = 1,
    [Display(Name = "Lisanslı")] Licensed = 2,
    [Display(Name = "Süresi Dolmuş")] Expired = 3
}
