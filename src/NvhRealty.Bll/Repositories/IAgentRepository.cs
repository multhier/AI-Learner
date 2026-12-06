using NvhRealty.Core.Repositories;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Repositories;

public interface IAgentRepository : IRepository<Agent>
{
    Task<IReadOnlyList<Agent>> GetActiveOrderedAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Agent>> GetAllOrderedAsync(CancellationToken ct = default);
    Task<Agent?> GetFeaturedAsync(CancellationToken ct = default);
}
