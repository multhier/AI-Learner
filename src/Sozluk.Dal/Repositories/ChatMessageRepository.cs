using Microsoft.EntityFrameworkCore;
using Sozluk.Bll.Abstractions.Repositories;
using Sozluk.Bll.Dtos;
using Sozluk.Dal.Context;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Repositories;

public sealed class ChatMessageRepository(SozlukDbContext db) : EfRepository<ChatMessage>(db), IChatMessageRepository
{
    public async Task<IReadOnlyList<ChatMessageDto>> GetRecentAsync(int take, CancellationToken ct = default)
    {
        var latest = await Set.Where(m => !m.IsDeleted)
            .OrderByDescending(m => m.CreatedAt)
            .Take(take)
            .Select(m => new ChatMessageDto(m.Id, m.AuthorId, m.Author!.Nick, m.Body, m.CreatedAt, m.UpdatedAt, false))
            .ToListAsync(ct);
        latest.Reverse();
        return latest;
    }
}
