using WebKoy.Core.Entities;

namespace WebKoy.Model.Entities;

/// <summary>Destek konuşmasındaki tek bir mesaj. Yazarı tarafından düzenlenebilir.</summary>
public class ChatMessage : BaseEntity<int>
{
    public int ConversationId { get; set; }
    public ChatConversation Conversation { get; set; } = default!;

    public string SenderId { get; set; } = default!;
    public AppUser Sender { get; set; } = default!;

    /// <summary>Mesaj yönetim ekibinden mi geldi?</summary>
    public bool FromStaff { get; set; }

    public string Body { get; set; } = default!;
    public DateTime? EditedAt { get; set; }
}
