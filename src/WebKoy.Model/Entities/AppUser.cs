using Microsoft.AspNetCore.Identity;
using WebKoy.Core.Entities;

namespace WebKoy.Model.Entities;

/// <summary>Platform kullanıcısı. Kimlik alanları ASP.NET Core Identity'den gelir.</summary>
public class AppUser : IdentityUser, IEntity<string>
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Kullanıcının tek sitesi (kullanıcı adı = site adı).</summary>
    public Site? Site { get; set; }
}
