using NvhRealty.Core.Repositories;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Repositories;

public interface IChatConversationRepository : IRepository<ChatConversation>
{
    Task<ChatConversation?> GetOpenByVisitorAsync(string visitorKey, CancellationToken ct = default);
    Task<ChatConversation?> GetWithMessagesAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<ChatConversation>> GetRecentAsync(int count, CancellationToken ct = default);
}
