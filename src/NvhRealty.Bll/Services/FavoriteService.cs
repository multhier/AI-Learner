using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Bll.UnitOfWork;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Services;

public sealed class FavoriteService : IFavoriteService
{
    private readonly IAppUnitOfWork _uow;
    public FavoriteService(IAppUnitOfWork uow) => _uow = uow;

    public Task<bool> IsFavoriteAsync(string userId, int listingId, CancellationToken ct = default) =>
        _uow.Repository<FavoriteListing>().AnyAsync(f => f.UserId == userId && f.ListingId == listingId, ct);

    public async Task<OperationResult<bool>> ToggleAsync(string userId, int listingId, CancellationToken ct = default)
    {
        if (!await _uow.Listings.AnyAsync(l => l.Id == listingId, ct))
            return OperationResult<bool>.Failure("İlan bulunamadı.");

        var repo = _uow.Repository<FavoriteListing>();
        var existing = await repo.FirstOrDefaultAsync(f => f.UserId == userId && f.ListingId == listingId, ct);
        if (existing is null) await repo.AddAsync(new FavoriteListing { UserId = userId, ListingId = listingId }, ct);
        else repo.Remove(existing);

        await _uow.SaveChangesAsync(ct);
        return OperationResult<bool>.Success(existing is null);
    }

    public Task<IReadOnlyList<Listing>> GetFavoritesAsync(string userId, CancellationToken ct = default) =>
        _uow.Listings.GetFavoritesAsync(userId, ct);
}
