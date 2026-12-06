using Microsoft.EntityFrameworkCore;
using NvhRealty.Bll.Repositories;
using NvhRealty.Dal.Context;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Repositories;

public sealed class AgentRepository : Repository<Agent>, IAgentRepository
{
    public AgentRepository(AppDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Agent>> GetActiveOrderedAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().Where(a => a.IsActive).OrderBy(a => a.SortOrder).ThenBy(a => a.LastName).ToListAsync(ct);

    public async Task<IReadOnlyList<Agent>> GetAllOrderedAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().OrderBy(a => a.SortOrder).ThenBy(a => a.LastName).ToListAsync(ct);

    public Task<Agent?> GetFeaturedAsync(CancellationToken ct = default) =>
        Set.AsNoTracking().Where(a => a.IsActive).OrderByDescending(a => a.IsFeatured).ThenBy(a => a.SortOrder).FirstOrDefaultAsync(ct);
}
