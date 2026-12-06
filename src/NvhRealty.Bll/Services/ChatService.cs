using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Bll.UnitOfWork;
using NvhRealty.Core.Abstractions;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Services;

/// <summary>
/// Canlı sohbet iş kuralları: mesaj gönderme, düzenleme, silme ve yetki kontrolü.
/// Gerçek zamanlı iletim (SignalR) bu sınıfın işi değildir; onu Web katmanındaki hub yapar (Single Responsibility).
/// </summary>
public sealed class ChatService : IChatService
{
    private const int MaxNameLength = 100;
    private readonly IAppUnitOfWork _uow;
    private readonly IDateTimeProvider _clock;

    public ChatService(IAppUnitOfWork uow, IDateTimeProvider clock)
    {
        _uow = uow;
        _clock = clock;
    }

    public async Task<ChatConversationDto> StartOrResumeAsync(string visitorKey, string visitorName, string? userId, CancellationToken ct = default)
    {
        var name = NormalizeName(visitorName);
        var conversation = await _uow.ChatConversations.GetOpenByVisitorAsync(visitorKey, ct);
        if (conversation is null)
        {
            conversation = new ChatConversation { VisitorKey = visitorKey, VisitorName = name, UserId = userId, LastMessageAt = _clock.UtcNow };
            await _uow.ChatConversations.AddAsync(conversation, ct);
            await _uow.SaveChangesAsync(ct);
        }
        else if (conversation.VisitorName != name && !string.IsNullOrWhiteSpace(visitorName))
        {
            conversation.VisitorName = name;
            await _uow.SaveChangesAsync(ct);
        }
        return (await GetDtoAsync(conversation.Id, forVisitor: true, ct))!;
    }

    public async Task<ChatConversationDto?> GetForVisitorAsync(string visitorKey, CancellationToken ct = default)
    {
        var conversation = await _uow.ChatConversations.GetOpenByVisitorAsync(visitorKey, ct);
        return conversation is null ? null : await GetDtoAsync(conversation.Id, forVisitor: true, ct);
    }

    public Task<ChatConversationDto?> GetForStaffAsync(int conversationId, string staffUserId, CancellationToken ct = default) =>
        GetDtoAsync(conversationId, forVisitor: false, ct);

    public async Task<IReadOnlyList<ChatConversationSummary>> GetRecentAsync(int count = 50, CancellationToken ct = default)
    {
        var list = await _uow.ChatConversations.GetRecentAsync(count, ct);
        return list.Select(c => new ChatConversationSummary(c.Id, c.VisitorName, c.IsClosed, c.LastMessageAt, c.UnreadByStaff,
            c.Messages.Where(m => !m.IsDeleted).OrderByDescending(m => m.CreatedAt).Select(m => m.Body).FirstOrDefault())).ToList();
    }

    public async Task<OperationResult<ChatMessageDto>> SendAsync(int conversationId, ChatActor sender, string body, CancellationToken ct = default)
    {
        var text = (body ?? "").Trim();
        if (text.Length == 0) return OperationResult<ChatMessageDto>.Failure("Mesaj boş olamaz.");
        if (text.Length > ChatMessage.MaxLength) return OperationResult<ChatMessageDto>.Failure($"Mesaj en fazla {ChatMessage.MaxLength} karakter olabilir.");

        var conversation = await _uow.ChatConversations.GetByIdAsync(conversationId, ct);
        if (conversation is null) return OperationResult<ChatMessageDto>.Failure("Sohbet bulunamadı.");
        if (conversation.IsClosed) return OperationResult<ChatMessageDto>.Failure("Bu sohbet kapatıldı.");
        if (sender.Type == ChatSenderType.Visitor && conversation.VisitorKey != sender.Key)
            return OperationResult<ChatMessageDto>.Failure("Bu sohbete mesaj gönderme yetkiniz yok.");

        var now = _clock.UtcNow;
        var message = new ChatMessage
        {
            ConversationId = conversationId,
            SenderType = sender.Type,
            SenderName = sender.Type == ChatSenderType.Visitor ? conversation.VisitorName : NormalizeName(sender.DisplayName),
            SenderUserId = sender.Type == ChatSenderType.Staff ? sender.Key : null,
            Body = text
        };
        await _uow.Repository<ChatMessage>().AddAsync(message, ct);

        conversation.LastMessageAt = now;
        if (sender.Type == ChatSenderType.Visitor) conversation.UnreadByStaff++;
        else conversation.UnreadByStaff = 0;

        await _uow.SaveChangesAsync(ct);
        return OperationResult<ChatMessageDto>.Success(ToDto(message));
    }

    public async Task<OperationResult<ChatMessageDto>> EditAsync(int messageId, ChatActor editor, string body, CancellationToken ct = default)
    {
        var text = (body ?? "").Trim();
        if (text.Length == 0) return OperationResult<ChatMessageDto>.Failure("Mesaj boş olamaz.");
        if (text.Length > ChatMessage.MaxLength) return OperationResult<ChatMessageDto>.Failure($"Mesaj en fazla {ChatMessage.MaxLength} karakter olabilir.");

        var (message, error) = await LoadOwnMessageAsync(messageId, editor, ct);
        if (message is null) return OperationResult<ChatMessageDto>.Failure(error!);

        if (message.Body != text)
        {
            message.Body = text;
            message.EditedAt = _clock.UtcNow;
            await _uow.SaveChangesAsync(ct);
        }
        return OperationResult<ChatMessageDto>.Success(ToDto(message));
    }

    public async Task<OperationResult<ChatMessageDto>> DeleteAsync(int messageId, ChatActor actor, CancellationToken ct = default)
    {
        var (message, error) = await LoadOwnMessageAsync(messageId, actor, ct);
        if (message is null) return OperationResult<ChatMessageDto>.Failure(error!);

        message.IsDeleted = true;
        await _uow.SaveChangesAsync(ct);
        return OperationResult<ChatMessageDto>.Success(ToDto(message));
    }

    public async Task MarkReadByStaffAsync(int conversationId, CancellationToken ct = default)
    {
        var conversation = await _uow.ChatConversations.GetByIdAsync(conversationId, ct);
        if (conversation is { UnreadByStaff: > 0 })
        {
            conversation.UnreadByStaff = 0;
            await _uow.SaveChangesAsync(ct);
        }
    }

    public async Task<OperationResult> CloseAsync(int conversationId, CancellationToken ct = default)
    {
        var conversation = await _uow.ChatConversations.GetByIdAsync(conversationId, ct);
        if (conversation is null) return OperationResult.Failure("Sohbet bulunamadı.");
        conversation.IsClosed = true;
        await _uow.SaveChangesAsync(ct);
        return OperationResult.Success();
    }

    public Task<bool> VisitorOwnsAsync(int conversationId, string visitorKey, CancellationToken ct = default) =>
        _uow.ChatConversations.AnyAsync(c => c.Id == conversationId && c.VisitorKey == visitorKey, ct);

    /// <summary>Mesajı yükler ve işlem yapan kişinin mesajın sahibi olduğunu doğrular.</summary>
    private async Task<(ChatMessage? Message, string? Error)> LoadOwnMessageAsync(int messageId, ChatActor actor, CancellationToken ct)
    {
        var message = await _uow.Repository<ChatMessage>().GetByIdAsync(messageId, ct);
        if (message is null || message.IsDeleted) return (null, "Mesaj bulunamadı.");

        var conversation = await _uow.ChatConversations.GetByIdAsync(message.ConversationId, ct);
        if (conversation is null) return (null, "Sohbet bulunamadı.");
        if (conversation.IsClosed) return (null, "Kapatılmış sohbetteki mesajlar değiştirilemez.");

        var isOwner = actor.Type switch
        {
            ChatSenderType.Visitor => message.SenderType == ChatSenderType.Visitor && conversation.VisitorKey == actor.Key,
            ChatSenderType.Staff => message.SenderType == ChatSenderType.Staff && message.SenderUserId == actor.Key,
            _ => false
        };
        return isOwner ? (message, null) : (null, "Yalnızca kendi mesajlarınızı düzenleyebilirsiniz.");
    }

    private async Task<ChatConversationDto?> GetDtoAsync(int conversationId, bool forVisitor, CancellationToken ct)
    {
        var c = await _uow.ChatConversations.GetWithMessagesAsync(conversationId, ct);
        if (c is null) return null;
        var messages = c.Messages.OrderBy(m => m.CreatedAt).ThenBy(m => m.Id)
            .Select(m => forVisitor ? ToDto(m).ForVisitor() : ToDto(m)).ToList();
        return new ChatConversationDto(c.Id, c.VisitorName, c.IsClosed, c.LastMessageAt, c.UnreadByStaff, messages);
    }

    private static ChatMessageDto ToDto(ChatMessage m) => new(
        m.Id, m.ConversationId, m.SenderType, m.SenderName,
        m.IsDeleted ? "" : m.Body, m.IsDeleted, m.EditedAt != null, m.CreatedAt, m.SenderUserId);

    private static string NormalizeName(string? name)
    {
        var n = (name ?? "").Trim();
        if (n.Length == 0) n = "Ziyaretçi";
        return n.Length > MaxNameLength ? n[..MaxNameLength] : n;
    }
}
