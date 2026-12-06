namespace Kivilcim.Model;

/// <summary>Kullanıcının akışında görmek istemediği etiketler.</summary>
public class HiddenTag
{
    public string UserId { get; set; } = "";
    public ApplicationUser User { get; set; } = null!;
    public string TagName { get; set; } = "";
}
