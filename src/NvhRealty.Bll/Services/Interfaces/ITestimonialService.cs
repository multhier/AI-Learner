using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Services.Interfaces;

public interface ITestimonialService
{
    Task<IReadOnlyList<Testimonial>> GetApprovedAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Testimonial>> GetAllAsync(CancellationToken ct = default);
    Task<Testimonial?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult<int>> SaveAsync(Testimonial testimonial, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
}
