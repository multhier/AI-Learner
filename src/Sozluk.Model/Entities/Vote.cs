using Sozluk.Core.Entities;

namespace Sozluk.Model.Entities;

/// <summary>Bir yazarın bir entry'ye verdiği artı (+1) ya da eksi (-1) oy.</summary>
public class Vote : BaseEntity
{
    public int EntryId { get; set; }
    public Entry? Entry { get; set; }

    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    public short Value { get; set; }
}
