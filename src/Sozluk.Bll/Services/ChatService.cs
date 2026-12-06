using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Infrastructure;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Common;
using Sozluk.Bll.Dtos;
using Sozluk.Core.Abstractions;
using Sozluk.Core.Results;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Services;

public sealed class ChatService(ISozlukUnitOfWork uow, IRealtimeNotifier notifier, IClock clock) : IChatService
{
    public Task<IReadOnlyList<ChatMessageDto>> GetRecentAsync(CancellationToken ct = default) =>
        uow.ChatMessages.GetRecentAsync(PageSizes.Chat, ct);

    public async Task<Result<ChatMessageDto>> SendAsync(int actorId, string body, CancellationToken ct = default)
    {
        var actor = await uow.Authors.GetByIdAsync(actorId, ct);
        if (actor == null || !actor.CanWrite) return Result<ChatMessageDto>.Forbidden("sohbete yazma yetkin yok");

        var error = TextRules.ValidateLength(body, 1, ChatMessage.MaxLength, "mesaj", out var clean);
        if (error != null) return Result<ChatMessageDto>.Invalid(error);

        var message = new ChatMessage { AuthorId = actorId, Body = clean, CreatedAt = clock.UtcNow };
        await uow.ChatMessages.AddAsync(message, ct);
        await uow.SaveChangesAsync(ct);

        var dto = ToDto(message, actor);
        await notifier.ChatMessageAddedAsync(dto);
        return Result<ChatMessageDto>.Ok(dto);
    }

    public async Task<Result<ChatMessageDto>> EditAsync(int actorId, int messageId, string body, CancellationToken ct = default)
    {
        var (message, actor, failure) = await LoadOwnAsync(actorId, messageId, ct);
        if (failure != null) return failure;

        var error = TextRules.ValidateLength(body, 1, ChatMessage.MaxLength, "mesaj", out var clean);
        if (error != null) return Result<ChatMessageDto>.Invalid(error);

        message!.Body = clean;
        message.UpdatedAt = clock.UtcNow;
        await uow.SaveChangesAsync(ct);

        var dto = ToDto(message, (await uow.Authors.GetByIdAsync(message.AuthorId, ct))!);
        await notifier.ChatMessageUpdatedAsync(dto);
        return Result<ChatMessageDto>.Ok(dto);
    }

    public async Task<Result<ChatMessageDto>> DeleteAsync(int actorId, int messageId, CancellationToken ct = default)
    {
        var (message, _, failure) = await LoadOwnAsync(actorId, messageId, ct);
        if (failure != null) return failure;

        message!.IsDeleted = true;
        await uow.SaveChangesAsync(ct);

        var dto = ToDto(message, (await uow.Authors.GetByIdAsync(message.AuthorId, ct))!) with { Body = "", IsDeleted = true };
        await notifier.ChatMessageUpdatedAsync(dto);
        return Result<ChatMessageDto>.Ok(dto);
    }

    /// <summary>Sohbet mesajını yalnızca yazan kişi ya da moderatör değiştirebilir.</summary>
    private async Task<(ChatMessage?, Author?, Result<ChatMessageDto>?)> LoadOwnAsync(int actorId, int messageId, CancellationToken ct)
    {
        var actor = await uow.Authors.GetByIdAsync(actorId, ct);
        if (actor == null || !actor.CanWrite) return (null, null, Result<ChatMessageDto>.Forbidden());

        var message = await uow.ChatMessages.GetByIdAsync(messageId, ct);
        if (message == null || message.IsDeleted) return (null, null, Result<ChatMessageDto>.NotFound("mesaj bulunamadı"));
        if (message.AuthorId != actorId && !actor.IsModerator)
            return (null, null, Result<ChatMessageDto>.Forbidden("yalnızca kendi mesajını düzenleyebilirsin"));

        return (message, actor, null);
    }

    private static ChatMessageDto ToDto(ChatMessage m, Author author) =>
        new(m.Id, m.AuthorId, author.Nick, m.Body, m.CreatedAt, m.UpdatedAt, m.IsDeleted);
}
