using WebKoy.Bll.Dtos;

namespace WebKoy.Bll.Services.Interfaces;

/// <summary>Hesap + site yaşam döngüsü. Kullanıcı ve sitesi tek işlemde (transaction) oluşturulur/silinir.</summary>
public interface IAccountService
{
    /// <summary>Site adı geçerli ve boşta mı? Hata mesajı ya da null döner.</summary>
    Task<string?> ValidateSiteNameAsync(string siteName);
    Task<RegisterResult> RegisterAsync(RegisterRequest request);

    /// <summary>Kullanıcıyı, sitesini, dosyalarını ve sosyal kayıtlarını kalıcı olarak siler.</summary>
    Task DeleteAccountAsync(string userId, string? confirmName);
}
