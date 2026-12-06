using NvhRealty.Bll.Models;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Services.Interfaces;

public interface IPostService
{
    Task<PagedResult<Post>> GetPublishedAsync(PostCategory category, int page, int pageSize, CancellationToken ct = default);
    Task<IReadOnlyList<PostArchiveYear>> GetArchiveAsync(PostCategory category, CancellationToken ct = default);
    Task<Post?> GetPublishedBySlugAsync(string slug, CancellationToken ct = default);
    Task<IReadOnlyList<Post>> GetAllAsync(CancellationToken ct = default);
    Task<Post?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult<int>> SaveAsync(Post post, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
}
