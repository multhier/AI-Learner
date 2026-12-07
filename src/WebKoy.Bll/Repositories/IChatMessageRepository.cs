using WebKoy.Core.Data;
using WebKoy.Bll.Dtos;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Repositories;

public interface IChatMessageRepository : IRepository<ChatMessage>
{
    Task<IReadOnlyList<ChatMessageDto>> GetHistoryAsync(int conversationId, int take);
    Task<ChatMessage?> GetWithSenderAsync(int id);
    Task<List<ChatMessage>> GetBySenderAsync(string senderId);
}
