using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sozluk.Bll.Abstractions.Infrastructure;

namespace Sozluk.Dal.Identity;

/// <summary>Güvenlik damgasını yenileyerek yazarın tüm açık oturumlarını düşürür.</summary>
public sealed class SecurityStampSessionInvalidator(UserManager<AppUser> users) : ISessionInvalidator
{
    public async Task InvalidateAsync(int authorId, CancellationToken ct = default)
    {
        var user = await users.Users.FirstOrDefaultAsync(u => u.AuthorId == authorId, ct);
        if (user != null) await users.UpdateSecurityStampAsync(user);
    }
}
