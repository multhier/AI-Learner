using System.ComponentModel.DataAnnotations;

namespace NvhRealty.Model.Enums;

/// <summary>İlanın kaynağı (şirket ilanı ya da MLS).</summary>
public enum ListingSource
{
    [Display(Name = "Şirket İlanı")] Company = 1,
    [Display(Name = "MLS İlanı")] Mls = 2
}
