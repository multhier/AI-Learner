using Microsoft.EntityFrameworkCore;
using Sozluk.Bll.Abstractions.Repositories;
using Sozluk.Bll.Dtos;
using Sozluk.Dal.Context;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Repositories;

public sealed class MessageRepository(SozlukDbContext db) : EfRepository<Message>(db), IMessageRepository
{
    private const int ConversationScan = 500;

    public async Task<IReadOnlyList<ConversationDto>> GetConversationsAsync(int authorId, CancellationToken ct = default)
    {
        var rows = await Set
            .Where(m => !m.IsDeleted && (m.SenderId == authorId || m.ReceiverId == authorId))
            .OrderByDescending(m => m.CreatedAt)
            .Take(ConversationScan)
            .Select(m => new
            {
                Other = m.SenderId == authorId ? m.Receiver!.Nick : m.Sender!.Nick,
                m.Body, m.CreatedAt,
                Unread = m.ReceiverId == authorId && !m.IsRead
            })
            .ToListAsync(ct);

        return rows.GroupBy(r => r.Other)
            .Select(g => new ConversationDto(g.Key, g.First().Body, g.First().CreatedAt, g.Count(x => x.Unread)))
            .ToList();
    }

    public async Task<IReadOnlyList<MessageDto>> GetThreadAsync(int authorId, int otherId, int take, CancellationToken ct = default)
    {
        var latest = await Project(Set.Where(m => !m.IsDeleted &&
                ((m.SenderId == authorId && m.ReceiverId == otherId) || (m.SenderId == otherId && m.ReceiverId == authorId)))
                .OrderByDescending(m => m.CreatedAt).Take(take), authorId)
            .ToListAsync(ct);
        latest.Reverse();
        return latest;
    }

    public async Task<IReadOnlyList<Message>> GetUnreadFromAsync(int receiverId, int senderId, CancellationToken ct = default) =>
        await Set.Where(m => m.ReceiverId == receiverId && m.SenderId == senderId && !m.IsRead).ToListAsync(ct);

    public Task<MessageDto?> GetViewAsync(int id, int viewerId, CancellationToken ct = default) =>
        Project(Set.Where(m => m.Id == id), viewerId).FirstOrDefaultAsync(ct);

    private static IQueryable<MessageDto> Project(IQueryable<Message> q, int viewerId) =>
        q.Select(m => new MessageDto(m.Id, m.SenderId, m.Sender!.Nick, m.ReceiverId, m.Receiver!.Nick,
            m.Body, m.CreatedAt, m.UpdatedAt, m.SenderId == viewerId));
}
