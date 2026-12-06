using Sozluk.Core.Entities;

namespace Sozluk.Model.Entities;

/// <summary>Yazarın favorilerine eklediği entry.</summary>
public class Favorite : BaseEntity
{
    public int EntryId { get; set; }
    public Entry? Entry { get; set; }

    public int AuthorId { get; set; }
    public Author? Author { get; set; }
}
