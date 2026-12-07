using System.ComponentModel.DataAnnotations;

namespace WebKoy.Web.Infrastructure;

/// <summary>Onay kutusunun işaretli olmasını zorunlu kılar. ([Range(typeof(bool))] jQuery doğrulamasında
/// "true" değerini sayı olarak okuyup formu hiç göndertmediği için bu öznitelik kullanılır.)</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class MustBeTrueAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is true;
}
