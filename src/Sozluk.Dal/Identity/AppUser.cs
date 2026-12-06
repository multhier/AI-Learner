using Microsoft.AspNetCore.Identity;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Identity;

/// <summary>
/// Giriş hesabı (ASP.NET Core Identity). Domain'deki <see cref="Author"/> ile 1-1 bağlıdır;
/// böylece Model katmanı Identity paketine bağımlı olmaz.
/// </summary>
public class AppUser : IdentityUser<int>
{
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
}
