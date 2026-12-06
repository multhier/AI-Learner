using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Bll.UnitOfWork;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Services;

public sealed class TestimonialService : ITestimonialService
{
    private readonly IAppUnitOfWork _uow;
    public TestimonialService(IAppUnitOfWork uow) => _uow = uow;

    public Task<IReadOnlyList<Testimonial>> GetApprovedAsync(CancellationToken ct = default) => _uow.Testimonials.GetApprovedAsync(null, ct);

    public Task<IReadOnlyList<Testimonial>> GetAllAsync(CancellationToken ct = default) => _uow.Testimonials.GetAllWithAgentAsync(ct);

    public Task<Testimonial?> GetByIdAsync(int id, CancellationToken ct = default) => _uow.Testimonials.GetByIdAsync(id, ct);

    public async Task<OperationResult<int>> SaveAsync(Testimonial testimonial, CancellationToken ct = default)
    {
        if (testimonial.AgentId is int agentId && !await _uow.Agents.AnyAsync(a => a.Id == agentId, ct))
            return OperationResult<int>.Failure("Seçilen danışman bulunamadı.");

        if (testimonial.Id == 0) await _uow.Testimonials.AddAsync(testimonial, ct);
        else if (await _uow.Testimonials.AnyAsync(t => t.Id == testimonial.Id, ct)) _uow.Testimonials.Update(testimonial);
        else return OperationResult<int>.Failure("Yorum bulunamadı.");

        await _uow.SaveChangesAsync(ct);
        return OperationResult<int>.Success(testimonial.Id);
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var t = await _uow.Testimonials.GetByIdAsync(id, ct);
        if (t is null) return OperationResult.Failure("Yorum bulunamadı.");
        _uow.Testimonials.Remove(t);
        await _uow.SaveChangesAsync(ct);
        return OperationResult.Success();
    }
}
