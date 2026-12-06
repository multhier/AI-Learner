using Sozluk.Bll.Dtos;
using Sozluk.Core.Results;

namespace Sozluk.Bll.Abstractions.Services;

public interface IFavoriteService
{
    Task<Result<FavoriteResultDto>> ToggleAsync(int actorId, int entryId, CancellationToken ct = default);
}
