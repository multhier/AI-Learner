using Microsoft.AspNetCore.Identity;

namespace WebKoy.Bll.Common;

/// <summary>Identity hata kodlarını Türkçe, kullanıcıya gösterilebilir mesajlara çevirir.</summary>
public static class IdentityErrorTranslator
{
    public static string Translate(IdentityError e) => e.Code switch
    {
        "DuplicateEmail" => "Bu e-posta adresi zaten kayıtlı.",
        "DuplicateUserName" => "Bu site adı alınmış.",
        "InvalidEmail" => "Geçersiz e-posta adresi.",
        "PasswordTooShort" => "Şifre en az 8 karakter olmalı.",
        "PasswordRequiresDigit" => "Şifre en az bir rakam içermeli.",
        "PasswordRequiresLower" => "Şifre en az bir küçük harf içermeli.",
        "InvalidToken" => "Bağlantı geçersiz veya süresi dolmuş.",
        _ => e.Description,
    };
}
