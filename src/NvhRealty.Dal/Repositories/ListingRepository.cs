using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NvhRealty.Bll.Models;
using NvhRealty.Bll.Repositories;
using NvhRealty.Core.Results;
using NvhRealty.Dal.Context;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Dal.Repositories;

public sealed class ListingRepository : Repository<Listing>, IListingRepository
{
    public ListingRepository(AppDbContext db) : base(db) { }

    private IQueryable<Listing> ForCards() => Set.AsNoTracking()
        .Include(l => l.Neighborhood).ThenInclude(n => n!.Area)
        .Include(l => l.Agent)
        .Include(l => l.Photos.OrderBy(p => p.SortOrder));

    public async Task<PagedResult<Listing>> SearchAsync(IReadOnlyCollection<Expression<Func<Listing, bool>>> filters, ListingSort sort, int page, int pageSize, CancellationToken ct = default)
    {
        var q = ForCards();
        foreach (var f in filters) q = q.Where(f);

        q = sort switch
        {
            ListingSort.Oldest => q.OrderBy(l => l.ListedOn),
            ListingSort.PriceAsc => q.OrderBy(l => l.Price),
            ListingSort.PriceDesc => q.OrderByDescending(l => l.Price),
            ListingSort.BedsAsc => q.OrderBy(l => l.Bedrooms).ThenBy(l => l.Price),
            ListingSort.BedsDesc => q.OrderByDescending(l => l.Bedrooms).ThenBy(l => l.Price),
            _ => q.OrderByDescending(l => l.ListedOn)
        };

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var total = await q.CountAsync(ct);
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<Listing>(items, total, page, pageSize);
    }

    public Task<Listing?> GetDetailsAsync(int id, CancellationToken ct = default) =>
        ForCards().FirstOrDefaultAsync(l => l.Id == id, ct);

    public Task<Listing?> GetWithPhotosAsync(int id, CancellationToken ct = default) =>
        Set.Include(l => l.Photos.OrderBy(p => p.SortOrder)).FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<IReadOnlyList<Listing>> GetSimilarAsync(Listing listing, int count, CancellationToken ct = default) =>
        await ForCards()
            .Where(l => l.Id != listing.Id && l.ListingType == listing.ListingType && l.Status == ListingStatus.Active
                        && (l.NeighborhoodId == listing.NeighborhoodId || l.Bedrooms == listing.Bedrooms))
            .OrderByDescending(l => l.NeighborhoodId == listing.NeighborhoodId).ThenByDescending(l => l.ListedOn)
            .Take(count).ToListAsync(ct);

    public async Task<IReadOnlyList<Listing>> GetLatestAsync(ListingType type, int count, CancellationToken ct = default) =>
        await ForCards().Where(l => l.ListingType == type && l.Status != ListingStatus.Sold && l.Status != ListingStatus.Rented)
            .OrderByDescending(l => l.ListedOn).Take(count).ToListAsync(ct);

    public async Task<IReadOnlyList<Listing>> GetByAgentAsync(int agentId, int count, CancellationToken ct = default) =>
        await ForCards().Where(l => l.AgentId == agentId).OrderByDescending(l => l.ListedOn).Take(count).ToListAsync(ct);

    public async Task<IReadOnlyList<Listing>> GetFavoritesAsync(string userId, CancellationToken ct = default)
    {
        var ids = Db.FavoriteListings.Where(f => f.UserId == userId).Select(f => f.ListingId);
        return await ForCards().Where(l => ids.Contains(l.Id)).OrderByDescending(l => l.ListedOn).ToListAsync(ct);
    }
}
