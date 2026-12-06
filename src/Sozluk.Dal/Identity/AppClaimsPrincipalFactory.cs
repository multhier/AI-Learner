using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Sozluk.Bll.Abstractions;

namespace Sozluk.Dal.Identity;

/// <summary>
/// Oturum çerezine Author kimliğini ve sözlük rolünü (çaylak/yazar/moderatör/admin) claim olarak ekler.
/// SecurityStampValidator her doğrulamada bu fabrikayı yeniden çağırdığı için rol değişiklikleri kısa sürede yansır.
/// </summary>
public sealed class AppClaimsPrincipalFactory(
    UserManager<AppUser> userManager,
    RoleManager<AppRole> roleManager,
    IOptions<IdentityOptions> options,
    ISozlukUnitOfWork uow)
    : UserClaimsPrincipalFactory<AppUser, AppRole>(userManager, roleManager, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        var author = await uow.Authors.GetByIdAsync(user.AuthorId);
        if (author != null)
        {
            identity.AddClaim(new Claim(SozlukClaimTypes.AuthorId, author.Id.ToString()));
            identity.AddClaim(new Claim(ClaimTypes.Role, author.Role.ToString()));
        }
        return identity;
    }
}
