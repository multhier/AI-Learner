namespace Kivilcim.Model;

/// <summary>İki kullanıcı arasındaki özel mesaj.</summary>
public class Message
{
    public int Id { get; set; }
    public string SenderId { get; set; } = "";
    public ApplicationUser Sender { get; set; } = null!;
    public string RecipientId { get; set; } = "";
    public ApplicationUser Recipient { get; set; } = null!;
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}
