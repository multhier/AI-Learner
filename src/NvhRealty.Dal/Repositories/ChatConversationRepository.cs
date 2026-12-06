using Microsoft.EntityFrameworkCore;
using NvhRealty.Bll.Repositories;
using NvhRealty.Dal.Context;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Repositories;

public sealed class ChatConversationRepository : Repository<ChatConversation>, IChatConversationRepository
{
    public ChatConversationRepository(AppDbContext db) : base(db) { }

    public Task<ChatConversation?> GetOpenByVisitorAsync(string visitorKey, CancellationToken ct = default) =>
        Set.Where(c => c.VisitorKey == visitorKey && !c.IsClosed)
           .OrderByDescending(c => c.LastMessageAt).FirstOrDefaultAsync(ct);

    public Task<ChatConversation?> GetWithMessagesAsync(int id, CancellationToken ct = default) =>
        Set.Include(c => c.Messages.OrderBy(m => m.CreatedAt).ThenBy(m => m.Id)).FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<ChatConversation>> GetRecentAsync(int count, CancellationToken ct = default) =>
        await Set.AsNoTracking().Include(c => c.Messages.OrderBy(m => m.CreatedAt).ThenBy(m => m.Id))
            .OrderByDescending(c => c.LastMessageAt).Take(count).ToListAsync(ct);
}
