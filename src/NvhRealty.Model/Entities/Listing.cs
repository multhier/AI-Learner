using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NvhRealty.Core.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Model.Entities;

/// <summary>Satılık veya kiralık gayrimenkul ilanı.</summary>
public class Listing : BaseEntity, IHasTimestamps
{
    [Required(ErrorMessage = "Adres zorunludur."), StringLength(200), Display(Name = "Adres")]
    public string Address { get; set; } = "";

    [StringLength(30), Display(Name = "Daire No")]
    public string? Unit { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Semt seçin."), Display(Name = "Semt")]
    public int NeighborhoodId { get; set; }
    public Neighborhood? Neighborhood { get; set; }

    [Display(Name = "Danışman")]
    public int? AgentId { get; set; }
    public Agent? Agent { get; set; }

    [Display(Name = "İlan Tipi")] public ListingType ListingType { get; set; } = ListingType.Sale;
    [Display(Name = "Durum")] public ListingStatus Status { get; set; } = ListingStatus.Active;
    [Display(Name = "Mülk Tipi")] public PropertyType PropertyType { get; set; } = PropertyType.Condo;
    [Display(Name = "Kaynak")] public ListingSource Source { get; set; } = ListingSource.Company;
    [Display(Name = "Münhasır (Exclusive)")] public bool IsExclusive { get; set; }

    [Range(0, 999_999_999), Display(Name = "Fiyat ($)")] public decimal Price { get; set; }
    [Range(0, 50), Display(Name = "Yatak Odası (0 = Stüdyo)")] public int Bedrooms { get; set; }
    [Range(0, 50), Display(Name = "Banyo")] public decimal Bathrooms { get; set; }
    [Display(Name = "Aile Sayısı (Families)")] public int? Families { get; set; }
    [Display(Name = "Alan (ft²)")] public int? SquareFeet { get; set; }
    [Display(Name = "Aylık Gider ($)")] public decimal? MonthlyExpense { get; set; }
    [Display(Name = "Açıklama (HTML)")] public string? Description { get; set; }
    [StringLength(200), Display(Name = "İlan Sahibi (Courtesy Of)")] public string? CourtesyOf { get; set; }

    // Bina özellikleri
    [Display(Name = "Kapıcı")] public bool HasDoorman { get; set; }
    [Display(Name = "Asansör")] public bool HasElevator { get; set; }
    [Display(Name = "Çamaşırhane")] public bool HasLaundry { get; set; }
    [Display(Name = "Havuz")] public bool HasPool { get; set; }
    [Display(Name = "Açık Alan")] public bool HasOutdoorSpace { get; set; }
    [Display(Name = "Otopark")] public bool HasParking { get; set; }

    // Daire özellikleri
    [Display(Name = "Dairede Çamaşır Makinesi")] public bool LaundryInUnit { get; set; }
    [Display(Name = "Komisyonsuz (No Fee)")] public bool NoFee { get; set; }
    [Display(Name = "Özel Açık Alan")] public bool PrivateOutdoorSpace { get; set; }
    [Display(Name = "Kısa Dönem")] public bool IsShortTerm { get; set; }
    [Display(Name = "Merkezi Klima")] public bool CentralAirConditioning { get; set; }
    [Display(Name = "Kedi Olur")] public bool CatsOk { get; set; }
    [Display(Name = "Köpek Olur")] public bool DogsOk { get; set; }

    [StringLength(400), Display(Name = "Sanal Tur URL")] public string? VirtualTourUrl { get; set; }
    [Display(Name = "Açık Ev Tarihi")] public DateTime? OpenHouseAt { get; set; }
    [Display(Name = "Müsaitlik Tarihi")] public DateTime? AvailableOn { get; set; }
    [Display(Name = "İlan Tarihi")] public DateTime ListedOn { get; set; } = DateTime.UtcNow;
    [Display(Name = "Enlem")] public decimal? Latitude { get; set; }
    [Display(Name = "Boylam")] public decimal? Longitude { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<ListingPhoto> Photos { get; set; } = new List<ListingPhoto>();

    [NotMapped]
    public bool IsCommercial => (int)PropertyType >= (int)PropertyType.Commercial;

    [NotMapped]
    public string DisplayTitle =>
        (IsCommercial ? PropertyType.ToString() : Bedrooms == 0 ? "Stüdyo" : $"{Bedrooms} BR")
        + $" at {Address}" + (string.IsNullOrEmpty(Unit) ? "" : $", #{Unit}");
}
