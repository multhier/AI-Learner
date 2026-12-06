using System.ComponentModel.DataAnnotations;

namespace NvhRealty.Model.Enums;

/// <summary>Üyenin ilgilendiği ilan türü.</summary>
public enum InterestType
{
    [Display(Name = "Kiralık")] Rentals = 1,
    [Display(Name = "Satılık")] Sales = 2
}
