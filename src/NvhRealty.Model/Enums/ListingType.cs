using System.ComponentModel.DataAnnotations;

namespace NvhRealty.Model.Enums;

/// <summary>İlanın satılık mı kiralık mı olduğu. Orijinal sitede status=1,11,12 satış, 2,21 kiralıktı.</summary>
public enum ListingType
{
    [Display(Name = "Satılık")] Sale = 1,
    [Display(Name = "Kiralık")] Rental = 2
}
