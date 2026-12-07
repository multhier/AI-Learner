using WebKoy.Bll.Dtos;

namespace WebKoy.Bll.Services.Interfaces;

/// <summary>Kullanıcı ↔ destek ekibi sohbeti. Her kullanıcının tek bir konuşması vardır.</summary>
public interface IChatService
{
    Task<ChatThreadDto> GetThreadForUserAsync(string userId);
    Task<ChatThreadDto> GetThreadForStaffAsync(int conversationId);
    Task<ChatMessageDto> SendFromUserAsync(string userId, string? body);
    Task<ChatMessageDto> SendFromStaffAsync(string staffId, int conversationId, string? body);

    /// <summary>Mesajı yalnızca yazan kişi düzenleyebilir.</summary>
    Task<ChatMessageDto> EditAsync(string editorId, int messageId, string? body);
    Task<IReadOnlyList<ConversationSummaryDto>> ListConversationsAsync();
    Task<string> GetConversationOwnerAsync(int conversationId);
    Task<int> CountUnreadForStaffAsync();
}
