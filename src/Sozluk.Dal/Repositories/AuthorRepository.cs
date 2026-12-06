using Microsoft.EntityFrameworkCore;
using Sozluk.Bll.Abstractions.Repositories;
using Sozluk.Bll.Dtos;
using Sozluk.Dal.Context;
using Sozluk.Model.Entities;
using Sozluk.Model.Enums;

namespace Sozluk.Dal.Repositories;

public sealed class AuthorRepository(SozlukDbContext db) : EfRepository<Author>(db), IAuthorRepository
{
    public Task<Author?> GetByNickAsync(string nick, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(a => a.Nick == nick, ct);

    public Task<AuthorProfileDto?> GetProfileAsync(string nick, CancellationToken ct = default) =>
        Set.Where(a => a.Nick == nick)
            .Select(a => new AuthorProfileDto(
                a.Id, a.Nick, a.Role, a.Bio, a.IsBanned, a.CreatedAt,
                Db.Entries.Count(e => e.AuthorId == a.Id && !e.IsDeleted),
                Db.Topics.Count(t => t.CreatedById == a.Id),
                Db.Entries.Where(e => e.AuthorId == a.Id && !e.IsDeleted).Sum(e => (int?)e.UpVotes) ?? 0))
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<CaylakDto>> ListCaylaklarAsync(int take, CancellationToken ct = default) =>
        await Set.Where(a => a.Role == AuthorRole.Caylak && !a.IsBanned)
            .Select(a => new { a.Nick, a.CreatedAt, Count = Db.Entries.Count(e => e.AuthorId == a.Id && !e.IsDeleted) })
            .OrderByDescending(x => x.Count).ThenBy(x => x.CreatedAt)
            .Take(take)
            .Select(x => new CaylakDto(x.Nick, x.CreatedAt, x.Count))
            .ToListAsync(ct);
}
