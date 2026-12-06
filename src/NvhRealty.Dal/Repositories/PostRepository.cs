using Microsoft.EntityFrameworkCore;
using NvhRealty.Bll.Repositories;
using NvhRealty.Core.Results;
using NvhRealty.Dal.Context;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Dal.Repositories;

public sealed class PostRepository : Repository<Post>, IPostRepository
{
    public PostRepository(AppDbContext db) : base(db) { }

    private IQueryable<Post> Published(PostCategory category) =>
        Set.AsNoTracking().Where(p => p.Category == category && p.IsPublished);

    public async Task<PagedResult<Post>> GetPublishedPageAsync(PostCategory category, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        var q = Published(category).OrderByDescending(p => p.PublishedOn);
        var total = await q.CountAsync(ct);
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<Post>(items, total, page, pageSize);
    }

    public async Task<IReadOnlyList<Post>> GetArchiveAsync(PostCategory category, CancellationToken ct = default) =>
        await Published(category).OrderByDescending(p => p.PublishedOn).ToListAsync(ct);

    public async Task<IReadOnlyList<Post>> GetAllOrderedAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().OrderByDescending(p => p.PublishedOn).ToListAsync(ct);
}
