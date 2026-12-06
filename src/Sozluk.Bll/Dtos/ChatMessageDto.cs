namespace Sozluk.Bll.Dtos;

/// <summary>Canlı sohbet (genel oda) mesajı.</summary>
public sealed record ChatMessageDto(int Id, int AuthorId, string AuthorNick, string Body, DateTime CreatedAt, DateTime? UpdatedAt, bool IsDeleted = false);
