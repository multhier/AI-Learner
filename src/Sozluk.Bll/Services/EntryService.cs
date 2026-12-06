using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Infrastructure;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Common;
using Sozluk.Bll.Dtos;
using Sozluk.Core.Abstractions;
using Sozluk.Core.Results;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Services;

public sealed class EntryService(ISozlukUnitOfWork uow, IRealtimeNotifier notifier, IClock clock) : IEntryService
{
    public async Task<Result<EntryDto>> GetAsync(int entryId, int? viewerId, CancellationToken ct = default)
    {
        var dto = await uow.Entries.GetViewAsync(entryId, viewerId, ct);
        return dto == null ? Result<EntryDto>.NotFound("böyle bir entry yok") : Result<EntryDto>.Ok(dto);
    }

    public async Task<Result<EntryDto>> AddAsync(int actorId, int topicId, string content, CancellationToken ct = default)
    {
        var actor = await uow.Authors.GetByIdAsync(actorId, ct);
        if (actor == null || !actor.CanWrite) return Result<EntryDto>.Forbidden("yazma yetkin yok");

        var topic = await uow.Topics.GetByIdAsync(topicId, ct);
        if (topic == null) return Result<EntryDto>.NotFound("böyle bir başlık yok");
        if (topic.IsLocked && !actor.IsModerator) return Result<EntryDto>.Forbidden("başlık kilitli");

        var error = TextRules.ValidateLength(content, Entry.MinLength, Entry.MaxLength, "entry", out var clean);
        if (error != null) return Result<EntryDto>.Invalid(error);

        var now = clock.UtcNow;
        var entry = new Entry { TopicId = topicId, AuthorId = actorId, Content = clean, CreatedAt = now };
        await uow.Entries.AddAsync(entry, ct);
        topic.EntryAdded(now);
        await uow.SaveChangesAsync(ct);

        var dto = (await uow.Entries.GetViewAsync(entry.Id, actorId, ct))!;
        await notifier.EntryAddedAsync(dto);
        return Result<EntryDto>.Ok(dto);
    }

    public async Task<Result<EntryDto>> UpdateAsync(int actorId, int entryId, string content, CancellationToken ct = default)
    {
        var (entry, actor, failure) = await LoadEditableAsync(actorId, entryId, ct);
        if (failure != null) return Result<EntryDto>.Fail(failure.Error, failure.Message!);

        var error = TextRules.ValidateLength(content, Entry.MinLength, Entry.MaxLength, "entry", out var clean);
        if (error != null) return Result<EntryDto>.Invalid(error);

        if (clean != entry!.Content)
        {
            entry.Edit(clean, clock.UtcNow);
            await uow.SaveChangesAsync(ct);
        }

        var dto = (await uow.Entries.GetViewAsync(entry.Id, actor!.Id, ct))!;
        await notifier.EntryUpdatedAsync(dto);
        return Result<EntryDto>.Ok(dto);
    }

    public async Task<Result<TopicDto>> DeleteAsync(int actorId, int entryId, CancellationToken ct = default)
    {
        var (entry, _, failure) = await LoadEditableAsync(actorId, entryId, ct);
        if (failure != null) return Result<TopicDto>.Fail(failure.Error, failure.Message!);

        entry!.IsDeleted = true;
        entry.Topic!.EntryRemoved();
        await uow.SaveChangesAsync(ct);

        await notifier.EntryDeletedAsync(entry.TopicId, entry.Id);
        return Result<TopicDto>.Ok(TopicService.ToDto(entry.Topic));
    }

    public async Task<int> GetPageOfAsync(int topicId, int pageSize, CancellationToken ct = default)
    {
        var count = await uow.Entries.CountVisibleInTopicAsync(topicId, ct);
        return Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
    }

    /// <summary>Yalnızca entry'nin sahibi ya da moderatör düzenleyebilir/silebilir.</summary>
    private async Task<(Entry? Entry, Author? Actor, Result? Failure)> LoadEditableAsync(int actorId, int entryId, CancellationToken ct)
    {
        var actor = await uow.Authors.GetByIdAsync(actorId, ct);
        if (actor == null || !actor.CanWrite) return (null, null, Result.Forbidden("yazma yetkin yok"));

        var entry = await uow.Entries.GetWithTopicAsync(entryId, ct);
        if (entry == null || entry.IsDeleted) return (null, null, Result.NotFound("böyle bir entry yok"));
        if (entry.AuthorId != actorId && !actor.IsModerator) return (null, null, Result.Forbidden("bu entry senin değil"));

        return (entry, actor, null);
    }
}
