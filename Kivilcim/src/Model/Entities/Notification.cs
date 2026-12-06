namespace Kivilcim.Model;

/// <summary>Bir kullanıcıya giden bildirim: "X gönderini beğendi" gibi.</summary>
public class Notification
{
    public int Id { get; set; }
    public string RecipientId { get; set; } = "";
    public ApplicationUser Recipient { get; set; } = null!;
    public string ActorId { get; set; } = "";
    public ApplicationUser Actor { get; set; } = null!;
    public NotificationType Type { get; set; }
    public int? PostId { get; set; }
    public Post? Post { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
