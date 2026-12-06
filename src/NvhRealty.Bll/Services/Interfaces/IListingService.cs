using NvhRealty.Bll.Models;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Services.Interfaces;

public interface IListingService
{
    Task<PagedResult<Listing>> SearchAsync(ListingSearchCriteria criteria, CancellationToken ct = default);
    Task<Listing?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Listing>> GetSimilarAsync(Listing listing, int count = 3, CancellationToken ct = default);
    Task<IReadOnlyList<Listing>> GetLatestAsync(ListingType type, int count = 3, CancellationToken ct = default);
    Task<IReadOnlyList<Area>> GetAreasWithNeighborhoodsAsync(CancellationToken ct = default);

    // Yönetim
    Task<PagedResult<Listing>> GetAdminPageAsync(AdminListingFilter filter, CancellationToken ct = default);
    Task<Listing?> GetForEditAsync(int id, CancellationToken ct = default);
    Task<OperationResult<int>> SaveAsync(Listing listing, IReadOnlyList<string> photoUrls, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
}
