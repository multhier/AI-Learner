using NvhRealty.Bll.Abstractions;
using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Bll.Specifications;
using NvhRealty.Bll.UnitOfWork;
using NvhRealty.Core.Abstractions;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Services;

public sealed class ListingService : IListingService
{
    private static readonly System.Globalization.CultureInfo UsCulture = System.Globalization.CultureInfo.GetCultureInfo("en-US");
    private readonly IAppUnitOfWork _uow;
    private readonly IListingChangeNotifier _notifier;
    private readonly IDateTimeProvider _clock;

    public ListingService(IAppUnitOfWork uow, IListingChangeNotifier notifier, IDateTimeProvider clock)
    {
        _uow = uow;
        _notifier = notifier;
        _clock = clock;
    }

    public Task<PagedResult<Listing>> SearchAsync(ListingSearchCriteria criteria, CancellationToken ct = default)
    {
        var page = Math.Max(1, criteria.Page);
        var size = Math.Clamp(criteria.PageSize, 1, 200);
        return _uow.Listings.SearchAsync(ListingSpecification.FromCriteria(criteria, _clock.UtcNow), criteria.Sort, page, size, ct);
    }

    public Task<Listing?> GetDetailsAsync(int id, CancellationToken ct = default) => _uow.Listings.GetDetailsAsync(id, ct);

    public Task<IReadOnlyList<Listing>> GetSimilarAsync(Listing listing, int count = 3, CancellationToken ct = default) =>
        _uow.Listings.GetSimilarAsync(listing, count, ct);

    public Task<IReadOnlyList<Listing>> GetLatestAsync(ListingType type, int count = 3, CancellationToken ct = default) =>
        _uow.Listings.GetLatestAsync(type, count, ct);

    public Task<IReadOnlyList<Area>> GetAreasWithNeighborhoodsAsync(CancellationToken ct = default) =>
        _uow.Areas.GetWithNeighborhoodsAsync(ct);

    public Task<PagedResult<Listing>> GetAdminPageAsync(AdminListingFilter filter, CancellationToken ct = default) =>
        _uow.Listings.SearchAsync(ListingSpecification.FromAdminFilter(filter), ListingSort.Recent, Math.Max(1, filter.Page), filter.PageSize, ct);

    public Task<Listing?> GetForEditAsync(int id, CancellationToken ct = default) => _uow.Listings.GetWithPhotosAsync(id, ct);

    public async Task<OperationResult<int>> SaveAsync(Listing listing, IReadOnlyList<string> photoUrls, CancellationToken ct = default)
    {
        if (!await _uow.Repository<Neighborhood>().AnyAsync(n => n.Id == listing.NeighborhoodId, ct))
            return OperationResult<int>.Failure("Geçerli bir semt seçin.");
        if (listing.AgentId is int agentId && !await _uow.Agents.AnyAsync(a => a.Id == agentId, ct))
            return OperationResult<int>.Failure("Seçilen danışman bulunamadı.");
        if (listing.Id != 0 && !await _uow.Listings.AnyAsync(l => l.Id == listing.Id, ct))
            return OperationResult<int>.Failure("İlan bulunamadı.");

        var photos = photoUrls.Where(u => !string.IsNullOrWhiteSpace(u)).Select((u, i) => new ListingPhoto { Url = u.Trim(), SortOrder = i }).ToList();

        await _uow.ExecuteInTransactionAsync(async token =>
        {
            if (listing.Id == 0)
            {
                listing.Photos = photos;
                await _uow.Listings.AddAsync(listing, token);
            }
            else
            {
                var photoRepo = _uow.Repository<ListingPhoto>();
                photoRepo.RemoveRange(await photoRepo.FindAsync(p => p.ListingId == listing.Id, token));
                foreach (var p in photos) p.ListingId = listing.Id;
                await photoRepo.AddRangeAsync(photos, token);
                listing.Photos = new List<ListingPhoto>();
                _uow.Listings.Update(listing);
            }
            await _uow.SaveChangesAsync(token);
        }, ct);

        await _notifier.ListingChangedAsync(new ListingChange(
            listing.Id, listing.DisplayTitle,
            listing.ListingType == ListingType.Rental ? listing.Price.ToString("C0", UsCulture) + "/ay" : listing.Price.ToString("C0", UsCulture),
            listing.Status.ToString(), listing.Status == ListingStatus.Active), ct);

        return OperationResult<int>.Success(listing.Id);
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var listing = await _uow.Listings.GetByIdAsync(id, ct);
        if (listing is null) return OperationResult.Failure("İlan bulunamadı.");

        await _uow.ExecuteInTransactionAsync(async token =>
        {
            // İlana bağlı mesajlar silinmez, yalnızca ilan bağlantısı kaldırılır.
            foreach (var m in await _uow.ContactMessages.FindAsync(m => m.ListingId == id, token)) m.ListingId = null;
            _uow.Listings.Remove(listing);
            await _uow.SaveChangesAsync(token);
        }, ct);
        await _notifier.ListingDeletedAsync(id, ct);
        return OperationResult.Success();
    }
}
