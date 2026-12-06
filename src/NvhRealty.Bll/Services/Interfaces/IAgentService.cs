using NvhRealty.Bll.Models;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Services.Interfaces;

public interface IAgentService
{
    Task<AgentDirectory> GetDirectoryAsync(AgentDirectoryQuery query, CancellationToken ct = default);
    Task<Agent?> GetFeaturedAsync(CancellationToken ct = default);
    Task<AgentProfile?> GetProfileAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Agent>> GetAllAsync(CancellationToken ct = default);
    Task<Agent?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult<int>> SaveAsync(Agent agent, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
}
