using WebKoy.Model.Entities;

namespace WebKoy.Bll.Services.Interfaces;

/// <summary>Yeni site açıldığında başlangıç dosyalarını oluşturur.</summary>
public interface ISiteProvisioner
{
    Task ProvisionAsync(Site site);
}
