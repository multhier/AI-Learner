namespace WebKoy.Bll.Dtos;

public class CommentDto
{
    public int Id { get; set; }
    public string AuthorId { get; set; } = "";
    public string AuthorSite { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public bool CanDelete { get; set; }
}
