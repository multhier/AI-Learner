using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;

namespace NvhRealty.Model.Entities;

/// <summary>
/// Üyenin favori ilanı. Kullanıcı Identity tablosunda (Dal katmanında) tutulduğu için
/// burada yalnızca UserId saklanır; domain, Identity'ye bağımlı olmaz.
/// </summary>
public class FavoriteListing : BaseEntity, IHasTimestamps
{
    [Required, StringLength(450)] public string UserId { get; set; } = "";
    public int ListingId { get; set; }
    public Listing? Listing { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
