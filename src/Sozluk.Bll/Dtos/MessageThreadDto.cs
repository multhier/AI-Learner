namespace Sozluk.Bll.Dtos;

public sealed record MessageThreadDto(int OtherId, string OtherNick, IReadOnlyList<MessageDto> Messages);
