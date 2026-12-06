using Microsoft.EntityFrameworkCore;
using Sozluk.Bll.Abstractions.Repositories;
using Sozluk.Bll.Dtos;
using Sozluk.Dal.Context;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Repositories;

public sealed class TopicRepository(SozlukDbContext db) : EfRepository<Topic>(db), ITopicRepository
{
    public Task<Topic?> GetByTitleAsync(string title, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(t => t.Title == title, ct);

    public async Task<IReadOnlyList<TopicSummaryDto>> SearchAsync(string term, int take, CancellationToken ct = default) =>
        await Set.Where(t => t.Title.Contains(term))
            .OrderByDescending(t => t.EntryCount)
            .Take(take)
            .Select(t => new TopicSummaryDto(t.Id, t.Title, t.Slug, t.EntryCount))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<TopicSummaryDto>> GetActiveAsync(DateTime from, DateTime to, bool orderByCount, int take, CancellationToken ct = default)
    {
        var grouped = Db.Entries
            .Where(e => !e.IsDeleted && e.CreatedAt >= from && e.CreatedAt < to)
            .GroupBy(e => e.TopicId)
            .Select(g => new { TopicId = g.Key, Count = g.Count(), Last = g.Max(x => x.CreatedAt) });

        var ordered = orderByCount
            ? grouped.OrderByDescending(x => x.Count).ThenByDescending(x => x.Last)
            : grouped.OrderByDescending(x => x.Last);

        var rows = await ordered.Take(take)
            .Join(Set, g => g.TopicId, t => t.Id, (g, t) => new { t.Id, t.Title, t.Slug, g.Count, g.Last })
            .ToListAsync(ct);

        // Join sonrası sıra garanti olmadığından bellekte yeniden sırala.
        var sorted = orderByCount
            ? rows.OrderByDescending(x => x.Count).ThenByDescending(x => x.Last)
            : rows.OrderByDescending(x => x.Last);
        return sorted.Select(x => new TopicSummaryDto(x.Id, x.Title, x.Slug, x.Count)).ToList();
    }
}
