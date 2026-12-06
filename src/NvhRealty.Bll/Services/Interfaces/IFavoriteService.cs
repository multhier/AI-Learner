using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Services.Interfaces;

public interface IFavoriteService
{
    Task<bool> IsFavoriteAsync(string userId, int listingId, CancellationToken ct = default);
    /// <returns>İşlemden sonra ilanın favoride olup olmadığı.</returns>
    Task<OperationResult<bool>> ToggleAsync(string userId, int listingId, CancellationToken ct = default);
    Task<IReadOnlyList<Listing>> GetFavoritesAsync(string userId, CancellationToken ct = default);
}
