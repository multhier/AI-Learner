namespace NvhRealty.Bll.Models;

/// <summary>Ayar anahtarları ve varsayılan değerleri.</summary>
public static class SiteSettingKeys
{
    public const string CompanyName = "CompanyName";
    public const string Slogan = "Slogan";
    public const string Address = "Address";
    public const string City = "City";
    public const string Phone = "Phone";
    public const string Email = "Email";
    public const string Facebook = "Facebook";
    public const string Twitter = "Twitter";
    public const string LinkedIn = "LinkedIn";
    public const string HomeListingsText = "HomeListingsText";
    public const string HomeToolsText = "HomeToolsText";

    public static readonly IReadOnlyDictionary<string, string> Defaults = new Dictionary<string, string>
    {
        [CompanyName] = "Horizon Realty (Demo)",
        [Slogan] = "Sizin, Ailenizin, Dostlarınızın... Hayatınızın Yanındayız!",
        [Address] = "100 Example Street, Suite 10",
        [City] = "New York, NY 10001",
        [Phone] = "(212) 555-0199",
        [Email] = "info@example.com",
        [Facebook] = "",
        [Twitter] = "",
        [LinkedIn] = "",
        [HomeListingsText] = "New York City, Miami ve Güneybatı Florida'da kiralık ve satılık ilanları olan, tam hizmet veren butik bir emlak firmasıyız.",
        [HomeToolsText] = "Kullanıcı dostu sitemiz, ihtiyaçlarınıza uyan mülkleri tek tıkla bulmanızı sağlar."
    };

    public static readonly IReadOnlyDictionary<string, string> Labels = new Dictionary<string, string>
    {
        [CompanyName] = "Şirket adı", [Slogan] = "Anasayfa sloganı", [Address] = "Adres", [City] = "Şehir / Posta kodu",
        [Phone] = "Telefon", [Email] = "E-posta", [Facebook] = "Facebook URL", [Twitter] = "X / Twitter URL", [LinkedIn] = "LinkedIn URL",
        [HomeListingsText] = "Anasayfa 'İlanlarımız' metni", [HomeToolsText] = "Anasayfa 'Araçlarımız' metni"
    };
}
