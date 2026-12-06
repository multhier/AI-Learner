using NvhRealty.Bll.Models;

namespace NvhRealty.Bll.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardStats> GetStatsAsync(CancellationToken ct = default);
}
