using System.ComponentModel.DataAnnotations;

namespace NvhRealty.Model.Enums;

/// <summary>Mülk tipi. 10 ve üzeri ticari tiplerdir.</summary>
public enum PropertyType
{
    [Display(Name = "Condo")] Condo = 1,
    [Display(Name = "Co-op")] Coop = 2,
    [Display(Name = "Townhouse")] Townhouse = 3,
    [Display(Name = "Müstakil Ev")] House = 4,
    [Display(Name = "Ticari")] Commercial = 10,
    [Display(Name = "Mağaza")] Retail = 11,
    [Display(Name = "Ofis")] Office = 12,
    [Display(Name = "Bina")] Building = 13,
    [Display(Name = "Arsa")] Land = 14,
    [Display(Name = "Yatırım")] Investment = 15
}
