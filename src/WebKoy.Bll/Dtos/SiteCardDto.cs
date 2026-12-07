namespace WebKoy.Bll.Dtos;

/// <summary>Keşfet ve ana sayfadaki site kartı.</summary>
public class SiteCardDto
{
    public string Name { get; set; } = "";
    public string? Title { get; set; }
    public string? Description { get; set; }
    public long Views { get; set; }
    public long Hits { get; set; }
    public int Followers { get; set; }
    public int Likes { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<string> Tags { get; set; } = new();
    public string Url { get; set; } = "";
}
