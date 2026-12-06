using Sozluk.Core.Results;

namespace Sozluk.Bll.Abstractions.Services;

public interface IReportService
{
    Task<Result> ReportAsync(int actorId, int entryId, string? reason, CancellationToken ct = default);
}
