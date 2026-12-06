namespace Kivilcim.Model;

public class Post
{
    public int Id { get; set; }

    public string AuthorId { get; set; } = "";
    public ApplicationUser Author { get; set; } = null!;

    public PostType Type { get; set; }
    public string? Title { get; set; }
    public string? Body { get; set; }
    public string? VideoPath { get; set; }
    public string? LinkUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Yeniden paylaşımsa (reblog) asıl gönderinin Id'si. Her zaman zincirin köküne işaret eder.</summary>
    public int? ReblogOfId { get; set; }
    public Post? ReblogOf { get; set; }
    public List<Post> Reblogs { get; set; } = new();

    /// <summary>Fotoğraf gönderisinin görselleri (en fazla 30), sırasıyla.</summary>
    public List<PostImage> Images { get; set; } = new();
    public List<PostTag> PostTags { get; set; } = new();
    public List<Like> Likes { get; set; } = new();
    public List<Reply> Replies { get; set; } = new();
}
