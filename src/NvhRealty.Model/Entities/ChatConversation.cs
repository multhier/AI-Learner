using System.ComponentModel.DataAnnotations;
using NvhRealty.Core.Entities;

namespace NvhRealty.Model.Entities;

/// <summary>Sağ alttaki canlı destek panelindeki bir ziyaretçinin sohbeti.</summary>
public class ChatConversation : BaseEntity, IHasTimestamps
{
    /// <summary>Ziyaretçiyi tanıyan anahtar (tarayıcı çerezinde saklanır).</summary>
    [Required, StringLength(64)] public string VisitorKey { get; set; } = "";
    [Required, StringLength(100)] public string VisitorName { get; set; } = "";
    [StringLength(450)] public string? UserId { get; set; }
    public bool IsClosed { get; set; }
    public DateTime LastMessageAt { get; set; }
    /// <summary>Yönetici panelinde okunmamış ziyaretçi mesajı sayısı.</summary>
    public int UnreadByStaff { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}
