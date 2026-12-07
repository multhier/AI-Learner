namespace WebKoy.Core.Exceptions;

/// <summary>İstenen kayıt bulunamadığında fırlatılır.</summary>
public class NotFoundException(string message, string errorType = "not_found") : BusinessException(message, errorType);
