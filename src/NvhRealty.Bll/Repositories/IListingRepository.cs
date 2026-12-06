using System.Linq.Expressions;
using NvhRealty.Bll.Models;
using NvhRealty.Core.Repositories;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Repositories;

/// <summary>İlanlara özel sorgular. Uygulaması Dal katmanındadır (Dependency Inversion).</summary>
public interface IListingRepository : IRepository<Listing>
{
    Task<PagedResult<Listing>> SearchAsync(IReadOnlyCollection<Expression<Func<Listing, bool>>> filters, ListingSort sort, int page, int pageSize, CancellationToken ct = default);
    Task<Listing?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<Listing?> GetWithPhotosAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Listing>> GetSimilarAsync(Listing listing, int count, CancellationToken ct = default);
    Task<IReadOnlyList<Listing>> GetLatestAsync(ListingType type, int count, CancellationToken ct = default);
    Task<IReadOnlyList<Listing>> GetByAgentAsync(int agentId, int count, CancellationToken ct = default);
    Task<IReadOnlyList<Listing>> GetFavoritesAsync(string userId, CancellationToken ct = default);
}
