using NvhRealty.Bll.Models;
using NvhRealty.Core.Results;

namespace NvhRealty.Bll.Services.Interfaces;

/// <summary>Sağ alttaki canlı destek sohbetinin iş kuralları.</summary>
public interface IChatService
{
    /// <summary>Ziyaretçinin açık sohbetini döndürür; yoksa yeni sohbet başlatır.</summary>
    Task<ChatConversationDto> StartOrResumeAsync(string visitorKey, string visitorName, string? userId, CancellationToken ct = default);
    Task<ChatConversationDto?> GetForVisitorAsync(string visitorKey, CancellationToken ct = default);
    Task<ChatConversationDto?> GetForStaffAsync(int conversationId, string staffUserId, CancellationToken ct = default);
    Task<IReadOnlyList<ChatConversationSummary>> GetRecentAsync(int count = 50, CancellationToken ct = default);

    Task<OperationResult<ChatMessageDto>> SendAsync(int conversationId, ChatActor sender, string body, CancellationToken ct = default);
    /// <summary>Mesajı düzenler. Yalnızca mesajı gönderen kişi düzenleyebilir.</summary>
    Task<OperationResult<ChatMessageDto>> EditAsync(int messageId, ChatActor editor, string body, CancellationToken ct = default);
    Task<OperationResult<ChatMessageDto>> DeleteAsync(int messageId, ChatActor actor, CancellationToken ct = default);

    Task MarkReadByStaffAsync(int conversationId, CancellationToken ct = default);
    Task<OperationResult> CloseAsync(int conversationId, CancellationToken ct = default);
    /// <summary>Ziyaretçinin bu sohbete erişim hakkı var mı?</summary>
    Task<bool> VisitorOwnsAsync(int conversationId, string visitorKey, CancellationToken ct = default);
}
