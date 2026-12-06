using System.Linq.Expressions;
using NvhRealty.Bll.Models;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Specifications;

/// <summary>
/// Arama kriterlerini saf LINQ ifadelerine çevirir. İş kuralı (hangi ilan hangi filtreye uyar) burada,
/// veritabanı sorgusunun çalıştırılması ise Dal katmanındadır.
/// </summary>
public static class ListingSpecification
{
    public static IReadOnlyCollection<Expression<Func<Listing, bool>>> FromCriteria(ListingSearchCriteria c, DateTime utcNow)
    {
        var f = new List<Expression<Func<Listing, bool>>>();

        if (c.Type is { } type) f.Add(l => l.ListingType == type);

        var statuses = new List<ListingStatus> { ListingStatus.Active };
        if (c.IncludePending) statuses.Add(ListingStatus.ApplicationPending);
        if (c.IncludeInContract) statuses.Add(ListingStatus.InContract);
        if (c.Sold) statuses.Add(ListingStatus.Sold);
        if (c.Rented) statuses.Add(ListingStatus.Rented);
        f.Add(l => statuses.Contains(l.Status));

        if (c.Mls && !c.Company) f.Add(l => l.Source == ListingSource.Mls);
        else if (!c.Mls && c.Company) f.Add(l => l.Source == ListingSource.Company);
        if (c.Exclusive) f.Add(l => l.IsExclusive);
        if (c.NewListings) { var since = utcNow.AddDays(-14); f.Add(l => l.ListedOn >= since); }

        if (c.Hoods.Count > 0) { var hoods = c.Hoods.ToList(); f.Add(l => hoods.Contains(l.NeighborhoodId)); }
        if (c.MinBeds is { } minBeds) f.Add(l => l.Bedrooms >= minBeds);
        if (c.MaxBeds is { } maxBeds) f.Add(l => l.Bedrooms <= maxBeds);
        if (c.MinBaths is { } minBaths) f.Add(l => l.Bathrooms >= minBaths);
        if (c.MinFamilies is { } minFam) f.Add(l => l.Families >= minFam);
        if (c.MinPrice is { } minPrice) f.Add(l => l.Price >= minPrice);
        if (c.MaxPrice is { } maxPrice) f.Add(l => l.Price <= maxPrice);
        if (c.MinSqft is { } minSqft) f.Add(l => l.SquareFeet >= minSqft);
        if (c.MaxMonthly is { } maxMonthly) f.Add(l => l.MonthlyExpense <= maxMonthly);

        if (c.Commercial) f.Add(l => (int)l.PropertyType >= (int)PropertyType.Commercial);
        if (c.PropertyTypes.Count > 0) { var types = c.PropertyTypes.ToList(); f.Add(l => types.Contains(l.PropertyType)); }

        if (c.Doorman) f.Add(l => l.HasDoorman);
        if (c.Elevator) f.Add(l => l.HasElevator);
        if (c.Laundry) f.Add(l => l.HasLaundry);
        if (c.Pool) f.Add(l => l.HasPool);
        if (c.Outdoor) f.Add(l => l.HasOutdoorSpace);
        if (c.Parking) f.Add(l => l.HasParking);
        if (c.LaundryInUnit) f.Add(l => l.LaundryInUnit);
        if (c.NoFee) f.Add(l => l.NoFee);
        if (c.PrivateOutdoor) f.Add(l => l.PrivateOutdoorSpace);
        if (c.ShortTerm) f.Add(l => l.IsShortTerm);
        if (c.OpenHouse) { var today = utcNow.Date; f.Add(l => l.OpenHouseAt != null && l.OpenHouseAt >= today); }
        if (c.VirtualTour) f.Add(l => l.VirtualTourUrl != null && l.VirtualTourUrl != "");
        if (c.CentralAc) f.Add(l => l.CentralAirConditioning);
        if (c.Cats) f.Add(l => l.CatsOk);
        if (c.Dogs) f.Add(l => l.DogsOk);
        if (c.AgentId is { } agentId) f.Add(l => l.AgentId == agentId);

        return f;
    }

    public static IReadOnlyCollection<Expression<Func<Listing, bool>>> FromAdminFilter(AdminListingFilter filter)
    {
        var f = new List<Expression<Func<Listing, bool>>>();
        if (!string.IsNullOrWhiteSpace(filter.Query))
        {
            var q = filter.Query.Trim();
            f.Add(l => l.Address.Contains(q) || (l.Unit != null && l.Unit.Contains(q)));
        }
        if (filter.Type is { } t) f.Add(l => l.ListingType == t);
        if (filter.Status is { } s) f.Add(l => l.Status == s);
        return f;
    }
}
