using Microsoft.EntityFrameworkCore;
using Sozluk.Bll.Abstractions.Repositories;
using Sozluk.Dal.Context;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Repositories;

public sealed class FavoriteRepository(SozlukDbContext db) : EfRepository<Favorite>(db), IFavoriteRepository
{
    public Task<Favorite?> GetAsync(int entryId, int authorId, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(f => f.EntryId == entryId && f.AuthorId == authorId, ct);
}
