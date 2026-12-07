using WebKoy.Bll.Dtos;

namespace WebKoy.Bll.Services.Interfaces;

public interface IModerationService
{
    Task<AdminDashboardDto> GetDashboardAsync(bool resolved);
    Task ResolveReportAsync(int reportId);
    Task BanAsync(string siteName, string? reason);
    Task UnbanAsync(string siteName);
}
