using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;

namespace NvhRealty.Model.Entities;

/// <summary>Semt (Upper East Side, Astoria ...). Her semt bir bölgeye bağlıdır.</summary>
public class Neighborhood : BaseEntity
{
    public int AreaId { get; set; }
    public Area? Area { get; set; }

    [Required, StringLength(100), Display(Name = "Semt")]
    public string Name { get; set; } = "";
}
