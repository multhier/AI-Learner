using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Common;
using Sozluk.Bll.Dtos;
using Sozluk.Bll.Enums;
using Sozluk.Core.Results;

namespace Sozluk.Bll.Services;

public sealed class AuthorService(ISozlukUnitOfWork uow) : IAuthorService
{
    private const int MaxBioLength = 1000;

    public async Task<Result<AuthorProfilePageDto>> GetProfileAsync(string nick, ProfileTab tab, int page, int? viewerId, CancellationToken ct = default)
    {
        var profile = await uow.Authors.GetProfileAsync(nick, ct);
        if (profile == null) return Result<AuthorProfilePageDto>.NotFound("böyle bir yazar yok");

        var entries = await uow.Entries.GetByAuthorAsync(profile.Id, tab, page, PageSizes.Profile, viewerId, ct);
        return Result<AuthorProfilePageDto>.Ok(new AuthorProfilePageDto(profile, tab, entries));
    }

    public async Task<Result<AuthorProfileDto>> GetOwnProfileAsync(int actorId, CancellationToken ct = default)
    {
        var author = await uow.Authors.GetByIdAsync(actorId, ct);
        if (author == null) return Result<AuthorProfileDto>.NotFound();
        var profile = await uow.Authors.GetProfileAsync(author.Nick, ct);
        return Result<AuthorProfileDto>.Ok(profile!);
    }

    public async Task<Result> UpdateBioAsync(int actorId, string? bio, CancellationToken ct = default)
    {
        var author = await uow.Authors.GetByIdAsync(actorId, ct);
        if (author == null) return Result.NotFound();

        var clean = bio?.Trim();
        if (clean?.Length > MaxBioLength) return Result.Invalid($"hakkımda en fazla {MaxBioLength} karakter olabilir");
        author.Bio = string.IsNullOrEmpty(clean) ? null : clean;
        await uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
