namespace Sozluk.Bll.Dtos;

public sealed record ConversationDto(string OtherNick, string LastBody, DateTime LastAt, int Unread);
