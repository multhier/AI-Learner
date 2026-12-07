using System.ComponentModel.DataAnnotations;

namespace WebKoy.Web.Models.ViewModels;

public class ResetPasswordViewModel
{
    public string UserId { get; set; } = "";
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "Şifre gerekli."), DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Şifre en az 8 karakter olmalı.")]
    [Display(Name = "Yeni şifre")]
    public string Password { get; set; } = "";

    [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
    [Display(Name = "Yeni şifre (tekrar)")]
    public string ConfirmPassword { get; set; } = "";
}
