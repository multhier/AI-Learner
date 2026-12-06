namespace Kivilcim.Model;

public class Like
{
    public string UserId { get; set; } = "";
    public ApplicationUser User { get; set; } = null!;
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
