using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using NvhRealty.Model.Enums;

namespace NvhRealty.Dal.Identity;

/// <summary>
/// Üye / yönetici hesabı. ASP.NET Core Identity'ye bağlı olduğu için domain (Model) katmanında değil,
/// altyapı (Dal) katmanında durur.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [StringLength(80)] public string? FirstName { get; set; }
    [StringLength(80)] public string? LastName { get; set; }
    public InterestType? InterestedIn { get; set; }

    public string DisplayName => string.IsNullOrWhiteSpace($"{FirstName} {LastName}".Trim()) ? (Email ?? UserName ?? "") : $"{FirstName} {LastName}".Trim();
}
