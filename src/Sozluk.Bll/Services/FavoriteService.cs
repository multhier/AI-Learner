using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Dtos;
using Sozluk.Core.Results;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Services;

public sealed class FavoriteService(ISozlukUnitOfWork uow) : IFavoriteService
{
    public async Task<Result<FavoriteResultDto>> ToggleAsync(int actorId, int entryId, CancellationToken ct = default)
    {
        var entry = await uow.Entries.GetByIdAsync(entryId, ct);
        if (entry == null || entry.IsDeleted) return Result<FavoriteResultDto>.NotFound("böyle bir entry yok");

        var fav = await uow.Favorites.GetAsync(entryId, actorId, ct);
        if (fav == null)
        {
            await uow.Favorites.AddAsync(new Favorite { EntryId = entryId, AuthorId = actorId }, ct);
            entry.FavoriteCount++;
        }
        else
        {
            uow.Favorites.Remove(fav);
            entry.FavoriteCount = Math.Max(0, entry.FavoriteCount - 1);
        }
        await uow.SaveChangesAsync(ct);
        return Result<FavoriteResultDto>.Ok(new FavoriteResultDto(entryId, entry.FavoriteCount, fav == null));
    }
}
