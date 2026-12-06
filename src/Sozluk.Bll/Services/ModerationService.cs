using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Infrastructure;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Dtos;
using Sozluk.Core.Results;
using Sozluk.Model.Entities;
using Sozluk.Model.Enums;

namespace Sozluk.Bll.Services;

public sealed class ModerationService(ISozlukUnitOfWork uow, IRealtimeNotifier notifier, ISessionInvalidator sessions) : IModerationService
{
    private const int ListSize = 100;

    public async Task<Result<ModerationDashboardDto>> GetDashboardAsync(int actorId, CancellationToken ct = default)
    {
        if (await GetModeratorAsync(actorId, ct) == null) return Result<ModerationDashboardDto>.Forbidden();

        var reports = await uow.Reports.ListOpenAsync(ListSize, ct);
        var caylaklar = await uow.Authors.ListCaylaklarAsync(ListSize, ct);
        return Result<ModerationDashboardDto>.Ok(new ModerationDashboardDto(reports, caylaklar));
    }

    public async Task<Result> ResolveReportAsync(int actorId, int reportId, bool deleteEntry, CancellationToken ct = default)
    {
        if (await GetModeratorAsync(actorId, ct) == null) return Result.Forbidden();

        var report = await uow.Reports.GetByIdAsync(reportId, ct);
        if (report == null) return Result.NotFound();
        report.IsResolved = true;

        Entry? deleted = null;
        if (deleteEntry)
        {
            var entry = await uow.Entries.GetWithTopicAsync(report.EntryId, ct);
            if (entry is { IsDeleted: false })
            {
                entry.IsDeleted = true;
                entry.Topic!.EntryRemoved();
                deleted = entry;
            }
        }
        await uow.SaveChangesAsync(ct);

        if (deleted != null) await notifier.EntryDeletedAsync(deleted.TopicId, deleted.Id);
        return Result.Ok();
    }

    /// <summary>Moderatör yalnızca çaylak/yazar atayabilir; moderatör/admin atamak admin işidir.</summary>
    public async Task<Result<int>> SetRoleAsync(int actorId, string nick, AuthorRole role, CancellationToken ct = default)
    {
        var actor = await GetModeratorAsync(actorId, ct);
        if (actor == null) return Result<int>.Forbidden();

        var target = await uow.Authors.GetByNickAsync(nick, ct);
        if (target == null) return Result<int>.NotFound("böyle bir yazar yok");
        if (!CanManage(actor, target) || (role >= AuthorRole.Moderator && actor.Role != AuthorRole.Admin))
            return Result<int>.Forbidden();

        target.Role = role;
        await uow.SaveChangesAsync(ct);
        return Result<int>.Ok(target.Id);
    }

    public async Task<Result> ToggleBanAsync(int actorId, string nick, CancellationToken ct = default)
    {
        var actor = await GetModeratorAsync(actorId, ct);
        if (actor == null) return Result.Forbidden();

        var target = await uow.Authors.GetByNickAsync(nick, ct);
        if (target == null) return Result.NotFound("böyle bir yazar yok");
        if (!CanManage(actor, target) || target.Id == actor.Id) return Result.Forbidden();

        target.IsBanned = !target.IsBanned;
        await uow.SaveChangesAsync(ct);
        if (target.IsBanned) await sessions.InvalidateAsync(target.Id, ct);
        return Result.Ok();
    }

    private static bool CanManage(Author actor, Author target) =>
        actor.Role == AuthorRole.Admin || target.Role < AuthorRole.Moderator;

    private async Task<Author?> GetModeratorAsync(int actorId, CancellationToken ct)
    {
        var actor = await uow.Authors.GetByIdAsync(actorId, ct);
        return actor is { IsModerator: true, IsBanned: false } ? actor : null;
    }
}
