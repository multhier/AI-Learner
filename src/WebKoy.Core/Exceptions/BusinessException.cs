namespace WebKoy.Core.Exceptions;

/// <summary>
/// Bir iş kuralı ihlali. Mesaj kullanıcıya gösterilebilir; <see cref="ErrorType"/> makinece okunur
/// (ör. API yanıtındaki error_type alanı).
/// </summary>
public class BusinessException(string message, string errorType = "invalid_request") : Exception(message)
{
    public string ErrorType { get; } = errorType;
}
