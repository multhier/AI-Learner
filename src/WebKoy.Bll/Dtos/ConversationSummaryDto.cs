namespace WebKoy.Bll.Dtos;

public sealed record ConversationSummaryDto(int Id, string UserId, string UserName, DateTime LastMessageAt, int UnreadByStaff, string? LastMessage);
