using Sozluk.Bll.Dtos;
using Sozluk.Core.Results;

namespace Sozluk.Bll.Abstractions.Services;

/// <summary>Sağ alttaki canlı sohbet panelinin genel odası.</summary>
public interface IChatService
{
    Task<IReadOnlyList<ChatMessageDto>> GetRecentAsync(CancellationToken ct = default);

    Task<Result<ChatMessageDto>> SendAsync(int actorId, string body, CancellationToken ct = default);

    Task<Result<ChatMessageDto>> EditAsync(int actorId, int messageId, string body, CancellationToken ct = default);

    Task<Result<ChatMessageDto>> DeleteAsync(int actorId, int messageId, CancellationToken ct = default);
}
