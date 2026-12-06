using System.ComponentModel.DataAnnotations;

namespace Sozluk.Web.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "nick gerekli")]
    [StringLength(40, MinimumLength = 3, ErrorMessage = "nick 3-40 karakter olmalı")]
    [RegularExpression(@"^[a-zA-Z0-9çğıöşüÇĞİÖŞÜ ._-]+$", ErrorMessage = "nick'te geçersiz karakter var")]
    public string Nick { get; set; } = "";

    [Required(ErrorMessage = "e-posta gerekli"), EmailAddress(ErrorMessage = "geçersiz e-posta")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "şifre gerekli"), StringLength(100, MinimumLength = 6, ErrorMessage = "şifre en az 6 karakter olmalı")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Compare(nameof(Password), ErrorMessage = "şifreler eşleşmiyor"), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}
