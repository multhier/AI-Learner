using Microsoft.AspNetCore.Identity;

namespace Kivilcim.Model;

public class ApplicationUser : IdentityUser
{
    /// <summary>Blog adresinde görünen benzersiz ad: /blog/{BlogName}</summary>
    public string? BlogName { get; set; }
    public string DisplayName { get; set; } = "";
    public string? Bio { get; set; }
    public string? AvatarPath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Post> Posts { get; set; } = new();
    public List<Follow> Followers { get; set; } = new();
    public List<Follow> Following { get; set; } = new();
    public List<HiddenTag> HiddenTags { get; set; } = new();
}
