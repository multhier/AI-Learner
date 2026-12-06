using NvhRealty.Core.Repositories;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Repositories;

public interface ITestimonialRepository : IRepository<Testimonial>
{
    Task<IReadOnlyList<Testimonial>> GetApprovedAsync(int? agentId = null, CancellationToken ct = default);
    Task<IReadOnlyList<Testimonial>> GetAllWithAgentAsync(CancellationToken ct = default);
}
