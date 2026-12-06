using Sozluk.Bll.Dtos;
using Sozluk.Core.Results;
using Sozluk.Model.Enums;

namespace Sozluk.Bll.Abstractions.Services;

public interface IModerationService
{
    Task<Result<ModerationDashboardDto>> GetDashboardAsync(int actorId, CancellationToken ct = default);

    Task<Result> ResolveReportAsync(int actorId, int reportId, bool deleteEntry, CancellationToken ct = default);

    Task<Result<int>> SetRoleAsync(int actorId, string nick, AuthorRole role, CancellationToken ct = default);

    Task<Result> ToggleBanAsync(int actorId, string nick, CancellationToken ct = default);
}
