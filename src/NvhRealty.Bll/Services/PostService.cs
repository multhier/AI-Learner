using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Bll.UnitOfWork;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Services;

public sealed class PostService : IPostService
{
    private readonly IAppUnitOfWork _uow;
    private readonly ISlugGenerator _slugs;

    public PostService(IAppUnitOfWork uow, ISlugGenerator slugs)
    {
        _uow = uow;
        _slugs = slugs;
    }

    public Task<PagedResult<Post>> GetPublishedAsync(PostCategory category, int page, int pageSize, CancellationToken ct = default) =>
        _uow.Posts.GetPublishedPageAsync(category, Math.Max(1, page), pageSize, ct);

    public async Task<IReadOnlyList<PostArchiveYear>> GetArchiveAsync(PostCategory category, CancellationToken ct = default)
    {
        var posts = await _uow.Posts.GetArchiveAsync(category, ct);
        return posts
            .GroupBy(p => p.PublishedOn.Year).OrderByDescending(g => g.Key)
            .Select(y => new PostArchiveYear(y.Key, y
                .GroupBy(p => p.PublishedOn.Month).OrderByDescending(m => m.Key)
                .Select(m => new PostArchiveMonth(m.Key, m.Select(p => new PostArchiveItem(p.Title, p.Slug, p.PublishedOn)).ToList()))
                .ToList()))
            .ToList();
    }

    public Task<Post?> GetPublishedBySlugAsync(string slug, CancellationToken ct = default) =>
        _uow.Posts.FirstOrDefaultAsync(p => p.Slug == slug && p.IsPublished, ct);

    public Task<IReadOnlyList<Post>> GetAllAsync(CancellationToken ct = default) => _uow.Posts.GetAllOrderedAsync(ct);

    public Task<Post?> GetByIdAsync(int id, CancellationToken ct = default) => _uow.Posts.GetByIdAsync(id, ct);

    public async Task<OperationResult<int>> SaveAsync(Post post, CancellationToken ct = default)
    {
        post.Slug = _slugs.Generate(string.IsNullOrWhiteSpace(post.Slug) ? post.Title : post.Slug);
        if (await _uow.Posts.AnyAsync(p => p.Slug == post.Slug && p.Id != post.Id, ct))
            return OperationResult<int>.Failure("Bu kısa ad başka bir yazıda kullanılıyor.");

        if (post.Id == 0) await _uow.Posts.AddAsync(post, ct);
        else if (await _uow.Posts.AnyAsync(p => p.Id == post.Id, ct)) _uow.Posts.Update(post);
        else return OperationResult<int>.Failure("Yazı bulunamadı.");

        await _uow.SaveChangesAsync(ct);
        return OperationResult<int>.Success(post.Id);
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var post = await _uow.Posts.GetByIdAsync(id, ct);
        if (post is null) return OperationResult.Failure("Yazı bulunamadı.");
        _uow.Posts.Remove(post);
        await _uow.SaveChangesAsync(ct);
        return OperationResult.Success();
    }
}
