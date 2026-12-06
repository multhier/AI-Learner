using NvhRealty.Bll.Models;
using NvhRealty.Model.Entities;

namespace NvhRealty.Web.Models.ViewModels;

/// <summary>
/// Sorgu dizesinden bağlanan arama modeli. İş kuralları <see cref="ListingSearchCriteria"/> (Bll) üzerinden çalışır;
/// burada yalnızca sunuma ait "görünüm" (liste / harita / bölünmüş) eklenir.
/// </summary>
public class ListingSearchQuery : ListingSearchCriteria
{
    public string View { get; set; } = "list";
}

public record SortOption(ListingSort Value, string Label);

public class ListingSearchResult
{
    public ListingSearchQuery Query { get; init; } = new();
    public IReadOnlyList<Listing> Items { get; init; } = Array.Empty<Listing>();
    public int TotalCount { get; init; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)Math.Max(1, Query.PageSize));
    public IReadOnlyList<Area> Areas { get; init; } = Array.Empty<Area>();
    public string Heading { get; init; } = "İlanlar";

    public static readonly SortOption[] SortOptions =
    {
        new(ListingSort.PriceAsc, "Fiyat (Düşükten Yükseğe)"),
        new(ListingSort.PriceDesc, "Fiyat (Yüksekten Düşüğe)"),
        new(ListingSort.BedsAsc, "Yatak Odası (Azdan Çoğa)"),
        new(ListingSort.BedsDesc, "Yatak Odası (Çoktan Aza)"),
        new(ListingSort.Oldest, "İlan Tarihi (Eskiden Yeniye)"),
        new(ListingSort.Recent, "İlan Tarihi (Yeniden Eskiye)")
    };
}
