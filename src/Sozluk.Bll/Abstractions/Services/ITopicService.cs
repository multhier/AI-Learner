using Sozluk.Bll.Dtos;
using Sozluk.Bll.Enums;
using Sozluk.Core.Results;

namespace Sozluk.Bll.Abstractions.Services;

public interface ITopicService
{
    Task<Result<TopicPageDto>> GetPageAsync(int topicId, int page, EntrySort sort, string? authorNick, int? viewerId, CancellationToken ct = default);

    Task<Result<TopicDto>> CreateAsync(int actorId, string title, string firstEntry, CancellationToken ct = default);

    Task<Result<TopicDto>> ToggleLockAsync(int actorId, int topicId, CancellationToken ct = default);
}
