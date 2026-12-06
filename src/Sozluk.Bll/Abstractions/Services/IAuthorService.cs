using Sozluk.Bll.Dtos;
using Sozluk.Bll.Enums;
using Sozluk.Core.Results;

namespace Sozluk.Bll.Abstractions.Services;

public interface IAuthorService
{
    Task<Result<AuthorProfilePageDto>> GetProfileAsync(string nick, ProfileTab tab, int page, int? viewerId, CancellationToken ct = default);

    Task<Result<AuthorProfileDto>> GetOwnProfileAsync(int actorId, CancellationToken ct = default);

    Task<Result> UpdateBioAsync(int actorId, string? bio, CancellationToken ct = default);
}
