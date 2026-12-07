using Microsoft.EntityFrameworkCore;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Repositories;
using WebKoy.Dal.Context;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Repositories;

public class ChatMessageRepository(AppDbContext db) : EfRepository<ChatMessage>(db), IChatMessageRepository
{
    public async Task<IReadOnlyList<ChatMessageDto>> GetHistoryAsync(int conversationId, int take)
    {
        var latest = await Set.AsNoTracking().Where(m => m.ConversationId == conversationId)
            .OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id).Take(take)
            .Select(m => new ChatMessageDto(m.Id, m.ConversationId, m.SenderId, m.Sender.UserName!, m.FromStaff, m.Body, m.CreatedAt, m.EditedAt))
            .ToListAsync();
        latest.Reverse(); // eskiden yeniye
        return latest;
    }

    public Task<ChatMessage?> GetWithSenderAsync(int id) => Set.Include(m => m.Sender).FirstOrDefaultAsync(m => m.Id == id);
    public Task<List<ChatMessage>> GetBySenderAsync(string senderId) => Set.Where(m => m.SenderId == senderId).ToListAsync();
}
