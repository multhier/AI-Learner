using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Model.Entities;

/// <summary>Canlı sohbetteki tek bir mesaj. Gönderen düzenleyebilir veya silebilir.</summary>
public class ChatMessage : BaseEntity, IHasTimestamps
{
    public const int MaxLength = 1000;

    public int ConversationId { get; set; }
    public ChatConversation? Conversation { get; set; }

    public ChatSenderType SenderType { get; set; }
    [Required, StringLength(100)] public string SenderName { get; set; } = "";
    /// <summary>Danışman mesajlarında gönderen kullanıcının Id'si.</summary>
    [StringLength(450)] public string? SenderUserId { get; set; }

    [Required, StringLength(MaxLength)] public string Body { get; set; } = "";
    public bool IsDeleted { get; set; }
    public DateTime? EditedAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
