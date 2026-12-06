using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Models;

/// <summary>Sohbette işlem yapan kişi: ziyaretçi (çerezdeki anahtarla) ya da danışman (kullanıcı Id'si ile).</summary>
public sealed record ChatActor(ChatSenderType Type, string Key, string DisplayName)
{
    public static ChatActor Visitor(string visitorKey, string name) => new(ChatSenderType.Visitor, visitorKey, name);
    public static ChatActor Staff(string userId, string name) => new(ChatSenderType.Staff, userId, name);
}

/// <param name="StaffUserId">Danışman mesajlarında gönderenin Id'si. Ziyaretçiye giden kopyada null'dır.</param>
public sealed record ChatMessageDto(
    int Id, int ConversationId, ChatSenderType SenderType, string SenderName,
    string Body, bool IsDeleted, bool IsEdited, DateTime SentAt, string? StaffUserId)
{
    /// <summary>Ziyaretçiye gönderilecek, danışman kimliği gizlenmiş kopya.</summary>
    public ChatMessageDto ForVisitor() => this with { StaffUserId = null };
}

public sealed record ChatConversationDto(
    int Id, string VisitorName, bool IsClosed, DateTime LastMessageAt, int UnreadByStaff,
    IReadOnlyList<ChatMessageDto> Messages);

public sealed record ChatConversationSummary(int Id, string VisitorName, bool IsClosed, DateTime LastMessageAt, int UnreadByStaff, string? LastMessage);
