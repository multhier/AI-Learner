namespace Sozluk.Bll.Dtos;

/// <summary>Özel mesaj. IsMine, mesajı okuyan yazara göre hesaplanır.</summary>
public sealed record MessageDto(
    int Id, int SenderId, string SenderNick, int ReceiverId, string ReceiverNick,
    string Body, DateTime CreatedAt, DateTime? UpdatedAt, bool IsMine);
