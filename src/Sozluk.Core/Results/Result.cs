namespace Sozluk.Core.Results;

/// <summary>Servis işlemlerinin sonucu: istisna fırlatmadan başarı/hata bilgisi taşır.</summary>
public class Result
{
    protected Result(bool succeeded, ResultError error, string? message)
    {
        Succeeded = succeeded;
        Error = error;
        Message = message;
    }

    public bool Succeeded { get; }

    public ResultError Error { get; }

    public string? Message { get; }

    public static Result Ok() => new(true, ResultError.None, null);

    public static Result Fail(ResultError error, string message) => new(false, error, message);

    public static Result NotFound(string message = "bulunamadı") => Fail(ResultError.NotFound, message);

    public static Result Forbidden(string message = "bu işlem için yetkin yok") => Fail(ResultError.Forbidden, message);

    public static Result Invalid(string message) => Fail(ResultError.Validation, message);
}
