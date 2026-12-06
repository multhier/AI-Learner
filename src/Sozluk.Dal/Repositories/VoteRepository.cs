using Microsoft.EntityFrameworkCore;
using Sozluk.Bll.Abstractions.Repositories;
using Sozluk.Dal.Context;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Repositories;

public sealed class VoteRepository(SozlukDbContext db) : EfRepository<Vote>(db), IVoteRepository
{
    public Task<Vote?> GetAsync(int entryId, int authorId, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(v => v.EntryId == entryId && v.AuthorId == authorId, ct);
}
