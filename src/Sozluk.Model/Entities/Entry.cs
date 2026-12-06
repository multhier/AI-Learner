using Sozluk.Core.Entities;

namespace Sozluk.Model.Entities;

/// <summary>Bir başlık altına yazılan tanım/görüş.</summary>
public class Entry : BaseEntity, ISoftDeletable, IEditable
{
    public const int MinLength = 2;
    public const int MaxLength = 10000;

    public int TopicId { get; set; }
    public Topic? Topic { get; set; }

    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    public string Content { get; set; } = "";

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public int UpVotes { get; set; }
    public int DownVotes { get; set; }
    public int FavoriteCount { get; set; }

    public int Score => UpVotes - DownVotes;

    public void Edit(string content, DateTime at)
    {
        Content = content;
        UpdatedAt = at;
    }

    /// <summary>Oy sayaçlarını günceller. delta: +1 oy eklendi, -1 oy geri alındı.</summary>
    public void ApplyVote(short value, int delta)
    {
        if (value > 0) UpVotes += delta;
        else DownVotes += delta;
    }
}
