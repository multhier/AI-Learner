using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Core.Results;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Services;

public sealed class ReportService(ISozlukUnitOfWork uow) : IReportService
{
    public async Task<Result> ReportAsync(int actorId, int entryId, string? reason, CancellationToken ct = default)
    {
        if (!await uow.Entries.AnyAsync(e => e.Id == entryId, ct)) return Result.NotFound("böyle bir entry yok");

        var clean = (reason ?? "").Trim();
        if (clean.Length == 0) clean = "belirtilmedi";
        if (clean.Length > Report.MaxReasonLength) clean = clean[..Report.MaxReasonLength];

        await uow.Reports.AddAsync(new Report { EntryId = entryId, ReporterId = actorId, Reason = clean }, ct);
        await uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
