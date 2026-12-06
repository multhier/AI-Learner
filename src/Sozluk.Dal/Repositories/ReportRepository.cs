using Microsoft.EntityFrameworkCore;
using Sozluk.Bll.Abstractions.Repositories;
using Sozluk.Bll.Dtos;
using Sozluk.Dal.Context;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Repositories;

public sealed class ReportRepository(SozlukDbContext db) : EfRepository<Report>(db), IReportRepository
{
    public async Task<IReadOnlyList<ReportDto>> ListOpenAsync(int take, CancellationToken ct = default) =>
        await Set.Where(r => !r.IsResolved)
            .OrderBy(r => r.CreatedAt)
            .Take(take)
            .Select(r => new ReportDto(
                r.Id, r.EntryId, r.Entry!.TopicId, r.Entry.Topic!.Title, r.Entry.Topic.Slug,
                r.Entry.Author!.Nick, r.Entry.Content, r.Entry.IsDeleted,
                r.Reporter!.Nick, r.Reason, r.CreatedAt))
            .ToListAsync(ct);
}
