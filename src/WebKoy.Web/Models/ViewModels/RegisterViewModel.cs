using System.ComponentModel.DataAnnotations;
using WebKoy.Web.Infrastructure;

namespace WebKoy.Web.Models.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Site adı gerekli.")]
    [Display(Name = "Site adı")]
    public string SiteName { get; set; } = "";

    [Required(ErrorMessage = "E-posta gerekli."), EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Şifre gerekli."), DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Şifre en az 8 karakter olmalı.")]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = "";

    [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
    [Display(Name = "Şifre (tekrar)")]
    public string ConfirmPassword { get; set; } = "";

    [Display(Name = "Etiketler (ilgi alanların, site konuları)")]
    public string? Tags { get; set; }

    [MustBeTrue(ErrorMessage = "Kullanım koşullarını kabul etmelisiniz.")]
    public bool AcceptTerms { get; set; }
}
