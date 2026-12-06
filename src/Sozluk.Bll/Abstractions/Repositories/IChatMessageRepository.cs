using Sozluk.Bll.Dtos;
using Sozluk.Core.Abstractions;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Abstractions.Repositories;

public interface IChatMessageRepository : IRepository<ChatMessage>
{
    /// <summary>Son mesajlar, eskiden yeniye sıralı.</summary>
    Task<IReadOnlyList<ChatMessageDto>> GetRecentAsync(int take, CancellationToken ct = default);
}
