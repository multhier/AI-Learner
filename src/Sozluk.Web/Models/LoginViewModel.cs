using System.ComponentModel.DataAnnotations;

namespace Sozluk.Web.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "nick ya da e-posta gerekli")]
    public string NickOrEmail { get; set; } = "";

    [Required(ErrorMessage = "şifre gerekli"), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}
