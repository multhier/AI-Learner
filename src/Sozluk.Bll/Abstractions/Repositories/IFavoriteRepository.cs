using Sozluk.Core.Abstractions;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Abstractions.Repositories;

public interface IFavoriteRepository : IRepository<Favorite>
{
    Task<Favorite?> GetAsync(int entryId, int authorId, CancellationToken ct = default);
}
