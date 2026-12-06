using Sozluk.Core.Entities;
using Sozluk.Model.Enums;

namespace Sozluk.Model.Entities;

/// <summary>
/// Sözlük yazarı (domain kullanıcısı). Giriş bilgileri Identity tarafında (Dal) tutulur;
/// buradaki nesne yalnızca sözlüğün iş kurallarıyla ilgili alanları taşır.
/// </summary>
public class Author : BaseEntity
{
    public string Nick { get; set; } = "";

    public AuthorRole Role { get; set; } = AuthorRole.Caylak;

    public string? Bio { get; set; }

    public bool IsBanned { get; set; }

    public ICollection<Entry> Entries { get; set; } = new List<Entry>();

    public bool IsModerator => Role >= AuthorRole.Moderator;

    public bool CanWrite => !IsBanned;
}
