using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;

namespace NvhRealty.Model.Entities;

/// <summary>İlana ait fotoğraf. SortOrder'a göre sıralanır; ilki kapak fotoğrafıdır.</summary>
public class ListingPhoto : BaseEntity
{
    public int ListingId { get; set; }
    public Listing? Listing { get; set; }

    [Required, StringLength(400)]
    public string Url { get; set; } = "";

    public int SortOrder { get; set; }
}
