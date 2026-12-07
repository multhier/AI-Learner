using WebKoy.Core.Entities;

namespace WebKoy.Model.Entities;

/// <summary>Bir kullanıcı ile yönetim ekibi arasındaki destek konuşması (kullanıcı başına bir tane).</summary>
public class ChatConversation : BaseEntity<int>
{
    public string UserId { get; set; } = default!;
    public AppUser User { get; set; } = default!;

    public DateTime LastMessageAt { get; set; } = DateTime.UtcNow;

    /// <summary>Kullanıcının yönetimden gelen ve henüz okumadığı mesaj sayısı.</summary>
    public int UnreadByUser { get; set; }

    /// <summary>Yönetimin kullanıcıdan gelen ve henüz okumadığı mesaj sayısı.</summary>
    public int UnreadByStaff { get; set; }

    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}
