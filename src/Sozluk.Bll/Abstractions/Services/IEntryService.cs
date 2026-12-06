using Sozluk.Bll.Dtos;
using Sozluk.Core.Results;

namespace Sozluk.Bll.Abstractions.Services;

public interface IEntryService
{
    Task<Result<EntryDto>> GetAsync(int entryId, int? viewerId, CancellationToken ct = default);

    Task<Result<EntryDto>> AddAsync(int actorId, int topicId, string content, CancellationToken ct = default);

    Task<Result<EntryDto>> UpdateAsync(int actorId, int entryId, string content, CancellationToken ct = default);

    Task<Result<TopicDto>> DeleteAsync(int actorId, int entryId, CancellationToken ct = default);

    /// <summary>Entry'nin bulunduğu başlık sayfa numarası (kronolojik).</summary>
    Task<int> GetPageOfAsync(int topicId, int pageSize, CancellationToken ct = default);
}
