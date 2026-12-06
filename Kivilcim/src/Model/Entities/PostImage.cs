namespace Kivilcim.Model;

/// <summary>Fotoğraf gönderisindeki tek bir görsel: yüklenen dosya ya da internet bağlantısı.</summary>
public class PostImage
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;
    /// <summary>Yüklenen dosyada "/uploads/posts/..." yolu, internetten eklenende tam adres.</summary>
    public string Url { get; set; } = "";
    public bool IsExternal { get; set; }
    public int SortOrder { get; set; }
}
