using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Bll.UnitOfWork;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Services;

public sealed class AgentService : IAgentService
{
    private readonly IAppUnitOfWork _uow;
    public AgentService(IAppUnitOfWork uow) => _uow = uow;

    public async Task<AgentDirectory> GetDirectoryAsync(AgentDirectoryQuery query, CancellationToken ct = default)
    {
        var all = await _uow.Agents.GetActiveOrderedAsync(ct);

        var languages = all
            .SelectMany(a => (a.Languages ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(l => l).ToList();

        IEnumerable<Agent> filtered = all;
        if (!string.IsNullOrWhiteSpace(query.Letter))
            filtered = filtered.Where(a => a.LastName.StartsWith(query.Letter, StringComparison.OrdinalIgnoreCase)
                                        || a.FirstName.StartsWith(query.Letter, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(query.Language))
            filtered = filtered.Where(a => (a.Languages ?? "").Contains(query.Language, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(query.Name))
            filtered = filtered.Where(a => a.FullName.Contains(query.Name, StringComparison.OrdinalIgnoreCase));

        var list = filtered.ToList();
        return new AgentDirectory
        {
            Management = list.Where(a => a.IsManagement).ToList(),
            Agents = list.Where(a => !a.IsManagement).OrderBy(a => a.FirstName).ToList(),
            Languages = languages
        };
    }

    public Task<Agent?> GetFeaturedAsync(CancellationToken ct = default) => _uow.Agents.GetFeaturedAsync(ct);

    public async Task<AgentProfile?> GetProfileAsync(int id, CancellationToken ct = default)
    {
        var agent = await _uow.Agents.FirstOrDefaultAsync(a => a.Id == id && a.IsActive, ct);
        if (agent is null) return null;
        return new AgentProfile
        {
            Agent = agent,
            Listings = await _uow.Listings.GetByAgentAsync(id, 12, ct),
            Testimonials = await _uow.Testimonials.GetApprovedAsync(id, ct)
        };
    }

    public Task<IReadOnlyList<Agent>> GetAllAsync(CancellationToken ct = default) => _uow.Agents.GetAllOrderedAsync(ct);

    public Task<Agent?> GetByIdAsync(int id, CancellationToken ct = default) => _uow.Agents.GetByIdAsync(id, ct);

    public async Task<OperationResult<int>> SaveAsync(Agent agent, CancellationToken ct = default)
    {
        if (agent.Id == 0) await _uow.Agents.AddAsync(agent, ct);
        else if (await _uow.Agents.AnyAsync(a => a.Id == agent.Id, ct)) _uow.Agents.Update(agent);
        else return OperationResult<int>.Failure("Danışman bulunamadı.");
        await _uow.SaveChangesAsync(ct);
        return OperationResult<int>.Success(agent.Id);
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var agent = await _uow.Agents.GetByIdAsync(id, ct);
        if (agent is null) return OperationResult.Failure("Danışman bulunamadı.");
        _uow.Agents.Remove(agent);
        await _uow.SaveChangesAsync(ct);
        return OperationResult.Success();
    }
}
