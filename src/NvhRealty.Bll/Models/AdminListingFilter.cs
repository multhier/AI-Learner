using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Models;

public class AdminListingFilter
{
    public string? Query { get; set; }
    public ListingType? Type { get; set; }
    public ListingStatus? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}
