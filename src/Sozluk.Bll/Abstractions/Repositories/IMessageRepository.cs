using Sozluk.Bll.Dtos;
using Sozluk.Core.Abstractions;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Abstractions.Repositories;

public interface IMessageRepository : IRepository<Message>
{
    Task<IReadOnlyList<ConversationDto>> GetConversationsAsync(int authorId, CancellationToken ct = default);

    Task<IReadOnlyList<MessageDto>> GetThreadAsync(int authorId, int otherId, int take, CancellationToken ct = default);

    Task<IReadOnlyList<Message>> GetUnreadFromAsync(int receiverId, int senderId, CancellationToken ct = default);

    Task<MessageDto?> GetViewAsync(int id, int viewerId, CancellationToken ct = default);
}
