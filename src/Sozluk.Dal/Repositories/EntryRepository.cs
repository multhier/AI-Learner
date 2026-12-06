using Microsoft.EntityFrameworkCore;
using Sozluk.Bll.Abstractions.Repositories;
using Sozluk.Bll.Dtos;
using Sozluk.Bll.Enums;
using Sozluk.Core.Paging;
using Sozluk.Dal.Context;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Repositories;

public sealed class EntryRepository(SozlukDbContext db) : EfRepository<Entry>(db), IEntryRepository
{
    /// <summary>Silinmemiş ve yazarı uzaklaştırılmamış entry'ler.</summary>
    private IQueryable<Entry> Visible => Set.Where(e => !e.IsDeleted && !e.Author!.IsBanned);

    public Task<Entry?> GetWithTopicAsync(int id, CancellationToken ct = default) =>
        Set.Include(e => e.Topic).FirstOrDefaultAsync(e => e.Id == id, ct);

    public Task<EntryDto?> GetViewAsync(int id, int? viewerId, CancellationToken ct = default) =>
        Project(Visible.Where(e => e.Id == id), viewerId).FirstOrDefaultAsync(ct);

    public async Task<PagedResult<EntryDto>> GetTopicPageAsync(int topicId, EntrySort sort, string? authorNick,
        DateTime todayStart, int page, int pageSize, int? viewerId, CancellationToken ct = default)
    {
        var q = Visible.Where(e => e.TopicId == topicId);
        if (sort == EntrySort.Today) q = q.Where(e => e.CreatedAt >= todayStart);
        if (!string.IsNullOrWhiteSpace(authorNick)) q = q.Where(e => e.Author!.Nick == authorNick);

        var total = await q.CountAsync(ct);
        page = PagedResult<EntryDto>.ClampPage(page, total, pageSize);

        var ordered = sort == EntrySort.Best
            ? q.OrderByDescending(e => e.UpVotes - e.DownVotes).ThenBy(e => e.Id)
            : q.OrderBy(e => e.Id);

        var items = await Project(ordered.Skip((page - 1) * pageSize).Take(pageSize), viewerId).ToListAsync(ct);
        if (sort != EntrySort.Best)
            items = items.Select((e, i) => e with { Number = (page - 1) * pageSize + i + 1 }).ToList();

        return new PagedResult<EntryDto>(items, page, pageSize, total);
    }

    public async Task<IReadOnlyList<EntryDto>> GetBestAsync(DateTime from, DateTime to, int take, int? viewerId, CancellationToken ct = default) =>
        await Project(Visible.Where(e => e.CreatedAt >= from && e.CreatedAt < to)
                .OrderByDescending(e => e.UpVotes - e.DownVotes).ThenByDescending(e => e.CreatedAt)
                .Take(take), viewerId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<EntryDto>> GetLatestAsync(int take, int? viewerId, CancellationToken ct = default) =>
        await Project(Visible.OrderByDescending(e => e.CreatedAt).Take(take), viewerId).ToListAsync(ct);

    public async Task<PagedResult<EntryDto>> GetByAuthorAsync(int authorId, ProfileTab tab, int page, int pageSize, int? viewerId, CancellationToken ct = default)
    {
        IQueryable<Entry> q = tab switch
        {
            ProfileTab.Favorites => Db.Favorites.Where(f => f.AuthorId == authorId)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => f.Entry!)
                .Where(e => !e.IsDeleted && !e.Author!.IsBanned),
            ProfileTab.Best => Visible.Where(e => e.AuthorId == authorId)
                .OrderByDescending(e => e.UpVotes - e.DownVotes).ThenByDescending(e => e.Id),
            _ => Visible.Where(e => e.AuthorId == authorId).OrderByDescending(e => e.CreatedAt)
        };

        var total = await q.CountAsync(ct);
        page = PagedResult<EntryDto>.ClampPage(page, total, pageSize);
        var items = await Project(q.Skip((page - 1) * pageSize).Take(pageSize), viewerId).ToListAsync(ct);
        return new PagedResult<EntryDto>(items, page, pageSize, total);
    }

    public async Task<int?> GetRandomIdAsync(CancellationToken ct = default)
    {
        var count = await Visible.CountAsync(ct);
        if (count == 0) return null;
        return await Visible.OrderBy(e => e.Id).Skip(Random.Shared.Next(count)).Select(e => (int?)e.Id).FirstOrDefaultAsync(ct);
    }

    public Task<int> CountVisibleInTopicAsync(int topicId, CancellationToken ct = default) =>
        Visible.CountAsync(e => e.TopicId == topicId, ct);

    /// <summary>Entry'leri, görüntüleyenin oy/favori bilgisiyle birlikte tek SQL sorgusunda DTO'ya çevirir.</summary>
    private IQueryable<EntryDto> Project(IQueryable<Entry> q, int? viewerId) =>
        q.Select(e => new EntryDto(
            e.Id, e.TopicId, e.Topic!.Title, e.Topic.Slug,
            e.AuthorId, e.Author!.Nick, e.Author.Role, e.Content,
            e.CreatedAt, e.UpdatedAt,
            e.UpVotes, e.DownVotes, e.FavoriteCount,
            viewerId == null ? (short)0
                : Db.Votes.Where(v => v.EntryId == e.Id && v.AuthorId == viewerId).Select(v => v.Value).FirstOrDefault(),
            viewerId != null && Db.Favorites.Any(f => f.EntryId == e.Id && f.AuthorId == viewerId),
            viewerId != null && e.AuthorId == viewerId,
            null));
}
