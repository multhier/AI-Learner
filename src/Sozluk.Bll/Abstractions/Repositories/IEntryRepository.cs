using Sozluk.Bll.Dtos;
using Sozluk.Bll.Enums;
using Sozluk.Core.Abstractions;
using Sozluk.Core.Paging;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Abstractions.Repositories;

public interface IEntryRepository : IRepository<Entry>
{
    Task<Entry?> GetWithTopicAsync(int id, CancellationToken ct = default);

    Task<EntryDto?> GetViewAsync(int id, int? viewerId, CancellationToken ct = default);

    Task<PagedResult<EntryDto>> GetTopicPageAsync(int topicId, EntrySort sort, string? authorNick, DateTime todayStart,
        int page, int pageSize, int? viewerId, CancellationToken ct = default);

    Task<IReadOnlyList<EntryDto>> GetBestAsync(DateTime from, DateTime to, int take, int? viewerId, CancellationToken ct = default);

    Task<IReadOnlyList<EntryDto>> GetLatestAsync(int take, int? viewerId, CancellationToken ct = default);

    Task<PagedResult<EntryDto>> GetByAuthorAsync(int authorId, ProfileTab tab, int page, int pageSize, int? viewerId, CancellationToken ct = default);

    Task<int?> GetRandomIdAsync(CancellationToken ct = default);

    Task<int> CountVisibleInTopicAsync(int topicId, CancellationToken ct = default);
}
