using Microsoft.EntityFrameworkCore;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Repositories;
using WebKoy.Dal.Context;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Repositories;

public class ChatConversationRepository(AppDbContext db) : EfRepository<ChatConversation>(db), IChatConversationRepository
{
    public Task<ChatConversation?> GetByUserAsync(string userId) => Set.FirstOrDefaultAsync(c => c.UserId == userId);

    public async Task<IReadOnlyList<ConversationSummaryDto>> ListSummariesAsync(int take) =>
        await Set.AsNoTracking().OrderByDescending(c => c.LastMessageAt).Take(take)
            .Select(c => new ConversationSummaryDto(
                c.Id, c.UserId, c.User.UserName!, c.LastMessageAt, c.UnreadByStaff,
                c.Messages.OrderByDescending(m => m.CreatedAt).Select(m => m.Body).FirstOrDefault()))
            .ToListAsync();

    public Task<int> CountUnreadByStaffAsync() => Set.CountAsync(c => c.UnreadByStaff > 0);
}
