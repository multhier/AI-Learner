using System.Security.Claims;
using Sozluk.Dal.Identity;
using Sozluk.Model.Enums;

namespace Sozluk.Web.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int? AuthorId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(SozlukClaimTypes.AuthorId), out var id) ? id : null;

    public static string? Nick(this ClaimsPrincipal user) => user.Identity?.Name;

    public static bool IsSignedIn(this ClaimsPrincipal user) => user.Identity?.IsAuthenticated == true && user.AuthorId() != null;

    public static AuthorRole Role(this ClaimsPrincipal user) =>
        Enum.TryParse<AuthorRole>(user.FindFirstValue(ClaimTypes.Role), out var r) ? r : AuthorRole.Caylak;

    public static bool IsModerator(this ClaimsPrincipal user) => user.IsSignedIn() && user.Role() >= AuthorRole.Moderator;
}
