using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;

namespace NvhRealty.Model.Entities;

/// <summary>Site geneli ayar (şirket adı, adres, telefon, sosyal medya ...).</summary>
public class SiteSetting : BaseEntity
{
    [Required, StringLength(100)] public string Key { get; set; } = "";
    [StringLength(2000)] public string? Value { get; set; }
}
