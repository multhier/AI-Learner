using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Common;
using Sozluk.Bll.Dtos;
using Sozluk.Bll.Enums;
using Sozluk.Core.Abstractions;
using Sozluk.Core.Results;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Services;

public sealed class TopicService(ISozlukUnitOfWork uow, ISlugGenerator slugs, IClock clock) : ITopicService
{
    public async Task<Result<TopicPageDto>> GetPageAsync(int topicId, int page, EntrySort sort, string? authorNick, int? viewerId, CancellationToken ct = default)
    {
        var topic = await uow.Topics.GetByIdAsync(topicId, ct);
        if (topic == null) return Result<TopicPageDto>.NotFound("böyle bir başlık yok");

        var entries = await uow.Entries.GetTopicPageAsync(topicId, sort, authorNick, clock.UtcNow.Date,
            page, PageSizes.Topic, viewerId, ct);

        return Result<TopicPageDto>.Ok(new TopicPageDto(ToDto(topic), entries, sort, authorNick));
    }

    public async Task<Result<TopicDto>> CreateAsync(int actorId, string title, string firstEntry, CancellationToken ct = default)
    {
        var actor = await uow.Authors.GetByIdAsync(actorId, ct);
        if (actor == null || !actor.CanWrite) return Result<TopicDto>.Forbidden("yazma yetkin yok");

        var normalized = slugs.NormalizeTitle(title);
        if (normalized.Length == 0) return Result<TopicDto>.Invalid("başlık boş olamaz");
        var error = TextRules.ValidateLength(firstEntry, Entry.MinLength, Entry.MaxLength, "entry", out var content);
        if (error != null) return Result<TopicDto>.Invalid(error);

        var existing = await uow.Topics.GetByTitleAsync(normalized, ct);
        if (existing != null) return Result<TopicDto>.Ok(ToDto(existing));

        var now = clock.UtcNow;
        var topic = new Topic
        {
            Title = normalized,
            Slug = slugs.CreateSlug(normalized),
            CreatedById = actorId,
            CreatedAt = now,
            LastEntryAt = now,
            EntryCount = 1
        };
        topic.Entries.Add(new Entry { AuthorId = actorId, Content = content, CreatedAt = now });

        await uow.Topics.AddAsync(topic, ct);
        await uow.SaveChangesAsync(ct);
        return Result<TopicDto>.Ok(ToDto(topic));
    }

    public async Task<Result<TopicDto>> ToggleLockAsync(int actorId, int topicId, CancellationToken ct = default)
    {
        var actor = await uow.Authors.GetByIdAsync(actorId, ct);
        if (actor is not { IsModerator: true }) return Result<TopicDto>.Forbidden();

        var topic = await uow.Topics.GetByIdAsync(topicId, ct);
        if (topic == null) return Result<TopicDto>.NotFound();

        topic.IsLocked = !topic.IsLocked;
        await uow.SaveChangesAsync(ct);
        return Result<TopicDto>.Ok(ToDto(topic));
    }

    internal static TopicDto ToDto(Topic t) => new(t.Id, t.Title, t.Slug, t.EntryCount, t.IsLocked, t.CreatedAt);
}
