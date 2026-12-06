using System.ComponentModel.DataAnnotations;

namespace NvhRealty.Model.Enums;

/// <summary>İlanın yaşam döngüsündeki durumu.</summary>
public enum ListingStatus
{
    [Display(Name = "Aktif")] Active = 1,
    [Display(Name = "Onay Bekliyor")] ApplicationPending = 2,
    [Display(Name = "Sözleşmede")] InContract = 3,
    [Display(Name = "Satıldı")] Sold = 4,
    [Display(Name = "Kiralandı")] Rented = 5
}
