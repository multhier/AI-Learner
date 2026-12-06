using Microsoft.EntityFrameworkCore;
using NvhRealty.Bll.Repositories;
using NvhRealty.Dal.Context;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Repositories;

public sealed class ContactMessageRepository : Repository<ContactMessage>, IContactMessageRepository
{
    public ContactMessageRepository(AppDbContext db) : base(db) { }

    public async Task<IReadOnlyList<ContactMessage>> GetLatestWithRelationsAsync(int count, CancellationToken ct = default) =>
        await Set.AsNoTracking().Include(m => m.Agent).Include(m => m.Listing)
            .OrderByDescending(m => m.CreatedAt).Take(count).ToListAsync(ct);
}
