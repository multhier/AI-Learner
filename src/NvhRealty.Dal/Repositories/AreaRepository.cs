using Microsoft.EntityFrameworkCore;
using NvhRealty.Bll.Repositories;
using NvhRealty.Dal.Context;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Repositories;

public sealed class AreaRepository : Repository<Area>, IAreaRepository
{
    public AreaRepository(AppDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Area>> GetWithNeighborhoodsAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().Include(a => a.Neighborhoods.OrderBy(n => n.Name)).OrderBy(a => a.SortOrder).ToListAsync(ct);
}
