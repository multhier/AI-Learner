namespace WebKoy.Bll.Dtos;

/// <summary>Bir konuşmanın başlığı ve mesajları. Kullanıcı henüz yazmadıysa <see cref="ConversationId"/> null'dır.</summary>
public sealed record ChatThreadDto(int? ConversationId, string UserId, string UserName, IReadOnlyList<ChatMessageDto> Messages);
