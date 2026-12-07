using System.ComponentModel.DataAnnotations;

namespace WebKoy.Web.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Site adı veya e-posta gerekli.")]
    [Display(Name = "Site adı veya e-posta")]
    public string Login { get; set; } = "";

    [Required(ErrorMessage = "Şifre gerekli."), DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = "";

    [Display(Name = "Beni hatırla")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
