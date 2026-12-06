using Microsoft.EntityFrameworkCore;
using NvhRealty.Bll.Repositories;
using NvhRealty.Dal.Context;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Repositories;

public sealed class TestimonialRepository : Repository<Testimonial>, ITestimonialRepository
{
    public TestimonialRepository(AppDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Testimonial>> GetApprovedAsync(int? agentId = null, CancellationToken ct = default) =>
        await Set.AsNoTracking().Include(t => t.Agent)
            .Where(t => t.IsApproved && (agentId == null || t.AgentId == agentId))
            .OrderByDescending(t => t.Date).ToListAsync(ct);

    public async Task<IReadOnlyList<Testimonial>> GetAllWithAgentAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().Include(t => t.Agent).OrderByDescending(t => t.Date).ToListAsync(ct);
}
