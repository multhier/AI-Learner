namespace WebKoy.Dal.Seed;

/// <summary>İlk çalıştırmada oluşturulacak yönetici hesabı (appsettings → "Seed"). Boş bırakılırsa atlanır.</summary>
public class SeedOptions
{
    public const string Section = "Seed";
    public string? AdminEmail { get; set; }
    public string? AdminPassword { get; set; }
    public string AdminSiteName { get; set; } = "yonetim";
}
