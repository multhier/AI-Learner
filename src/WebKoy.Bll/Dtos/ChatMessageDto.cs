namespace WebKoy.Bll.Dtos;

public sealed record ChatMessageDto(int Id, int ConversationId, string SenderId, string SenderName, bool FromStaff, string Body, DateTime CreatedAt, DateTime? EditedAt);
