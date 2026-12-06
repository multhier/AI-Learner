using NvhRealty.Core.Repositories;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Repositories;

public interface IPostRepository : IRepository<Post>
{
    Task<PagedResult<Post>> GetPublishedPageAsync(PostCategory category, int page, int pageSize, CancellationToken ct = default);
    Task<IReadOnlyList<Post>> GetArchiveAsync(PostCategory category, CancellationToken ct = default);
    Task<IReadOnlyList<Post>> GetAllOrderedAsync(CancellationToken ct = default);
}
