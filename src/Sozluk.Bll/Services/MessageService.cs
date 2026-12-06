using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Infrastructure;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Common;
using Sozluk.Bll.Dtos;
using Sozluk.Core.Abstractions;
using Sozluk.Core.Results;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Services;

public sealed class MessageService(ISozlukUnitOfWork uow, IRealtimeNotifier notifier, IClock clock) : IMessageService
{
    public Task<IReadOnlyList<ConversationDto>> GetConversationsAsync(int actorId, CancellationToken ct = default) =>
        uow.Messages.GetConversationsAsync(actorId, ct);

    public async Task<Result<MessageThreadDto>> GetThreadAsync(int actorId, string otherNick, CancellationToken ct = default)
    {
        var other = await uow.Authors.GetByNickAsync(otherNick, ct);
        if (other == null) return Result<MessageThreadDto>.NotFound("böyle bir yazar yok");

        var unread = await uow.Messages.GetUnreadFromAsync(actorId, other.Id, ct);
        if (unread.Count > 0)
        {
            foreach (var m in unread) m.IsRead = true;
            await uow.SaveChangesAsync(ct);
        }

        var messages = await uow.Messages.GetThreadAsync(actorId, other.Id, PageSizes.Thread, ct);
        return Result<MessageThreadDto>.Ok(new MessageThreadDto(other.Id, other.Nick, messages));
    }

    public async Task<Result<MessageDto>> SendAsync(int actorId, string toNick, string body, CancellationToken ct = default)
    {
        var actor = await uow.Authors.GetByIdAsync(actorId, ct);
        if (actor == null || !actor.CanWrite) return Result<MessageDto>.Forbidden("mesaj gönderme yetkin yok");

        var receiver = await uow.Authors.GetByNickAsync(toNick, ct);
        if (receiver == null) return Result<MessageDto>.NotFound("böyle bir yazar yok");
        if (receiver.Id == actorId) return Result<MessageDto>.Invalid("kendine mesaj atamazsın");

        var error = TextRules.ValidateLength(body, 1, Message.MaxLength, "mesaj", out var clean);
        if (error != null) return Result<MessageDto>.Invalid(error);

        var message = new Message { SenderId = actorId, ReceiverId = receiver.Id, Body = clean, CreatedAt = clock.UtcNow };
        await uow.Messages.AddAsync(message, ct);
        await uow.SaveChangesAsync(ct);

        var dto = (await uow.Messages.GetViewAsync(message.Id, actorId, ct))!;
        await notifier.PrivateMessageAddedAsync(dto);
        return Result<MessageDto>.Ok(dto);
    }

    public async Task<Result<MessageDto>> EditAsync(int actorId, int messageId, string body, CancellationToken ct = default)
    {
        var message = await uow.Messages.GetByIdAsync(messageId, ct);
        if (message == null || message.IsDeleted) return Result<MessageDto>.NotFound("mesaj bulunamadı");
        if (message.SenderId != actorId) return Result<MessageDto>.Forbidden("yalnızca kendi mesajını düzenleyebilirsin");

        var error = TextRules.ValidateLength(body, 1, Message.MaxLength, "mesaj", out var clean);
        if (error != null) return Result<MessageDto>.Invalid(error);

        message.Body = clean;
        message.UpdatedAt = clock.UtcNow;
        await uow.SaveChangesAsync(ct);

        var dto = (await uow.Messages.GetViewAsync(message.Id, actorId, ct))!;
        await notifier.PrivateMessageUpdatedAsync(dto);
        return Result<MessageDto>.Ok(dto);
    }
}
