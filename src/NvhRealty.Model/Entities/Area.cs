using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;

namespace NvhRealty.Model.Entities;

/// <summary>Bölge (Manhattan, Brooklyn, Queens ...).</summary>
public class Area : BaseEntity
{
    [Required, StringLength(100), Display(Name = "Bölge")]
    public string Name { get; set; } = "";

    public int SortOrder { get; set; }

    public ICollection<Neighborhood> Neighborhoods { get; set; } = new List<Neighborhood>();
}
