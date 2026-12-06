using Sozluk.Bll.Dtos;
using Sozluk.Core.Results;

namespace Sozluk.Bll.Abstractions.Services;

public interface IMessageService
{
    Task<IReadOnlyList<ConversationDto>> GetConversationsAsync(int actorId, CancellationToken ct = default);

    /// <summary>Konuşmayı getirir ve okunmamış mesajları okundu işaretler.</summary>
    Task<Result<MessageThreadDto>> GetThreadAsync(int actorId, string otherNick, CancellationToken ct = default);

    Task<Result<MessageDto>> SendAsync(int actorId, string toNick, string body, CancellationToken ct = default);

    Task<Result<MessageDto>> EditAsync(int actorId, int messageId, string body, CancellationToken ct = default);
}
