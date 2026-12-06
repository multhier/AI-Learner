using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Models;

/// <summary>
/// İlan arama kriterleri; orijinal sitedeki "More" filtre panelinin karşılığı.
/// </summary>
public class ListingSearchCriteria
{
    public ListingType? Type { get; set; }
    public List<int> Hoods { get; set; } = new();
    public int? MinBeds { get; set; }
    public int? MaxBeds { get; set; }
    public decimal? MinBaths { get; set; }
    public int? MinFamilies { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinSqft { get; set; }
    public decimal? MaxMonthly { get; set; }
    public List<PropertyType> PropertyTypes { get; set; } = new();

    public bool Commercial { get; set; }
    public bool Mls { get; set; } = true;
    public bool Company { get; set; } = true;
    public bool Exclusive { get; set; }
    public bool NewListings { get; set; }
    public bool IncludePending { get; set; } = true;
    public bool IncludeInContract { get; set; }
    public bool Sold { get; set; }
    public bool Rented { get; set; }

    public bool Doorman { get; set; }
    public bool Elevator { get; set; }
    public bool Laundry { get; set; }
    public bool Pool { get; set; }
    public bool Outdoor { get; set; }
    public bool Parking { get; set; }
    public bool LaundryInUnit { get; set; }
    public bool NoFee { get; set; }
    public bool PrivateOutdoor { get; set; }
    public bool ShortTerm { get; set; }
    public bool OpenHouse { get; set; }
    public bool VirtualTour { get; set; }
    public bool CentralAc { get; set; }
    public bool Cats { get; set; }
    public bool Dogs { get; set; }

    public int? AgentId { get; set; }
    public ListingSort Sort { get; set; } = ListingSort.Recent;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}
