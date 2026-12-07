using WebKoy.Core.Data;
using WebKoy.Bll.Dtos;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Repositories;

public interface IChatConversationRepository : IRepository<ChatConversation>
{
    Task<ChatConversation?> GetByUserAsync(string userId);
    Task<IReadOnlyList<ConversationSummaryDto>> ListSummariesAsync(int take);
    Task<int> CountUnreadByStaffAsync();
}
