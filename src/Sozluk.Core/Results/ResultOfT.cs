namespace Sozluk.Core.Results;

/// <summary>Değer döndüren servis sonucu.</summary>
public sealed class Result<T> : Result
{
    private Result(bool succeeded, T? value, ResultError error, string? message)
        : base(succeeded, error, message) => Value = value;

    public T? Value { get; }

    public static Result<T> Ok(T value) => new(true, value, ResultError.None, null);

    public static new Result<T> Fail(ResultError error, string message) => new(false, default, error, message);

    public static new Result<T> NotFound(string message = "bulunamadı") => Fail(ResultError.NotFound, message);

    public static new Result<T> Forbidden(string message = "bu işlem için yetkin yok") => Fail(ResultError.Forbidden, message);

    public static new Result<T> Invalid(string message) => Fail(ResultError.Validation, message);
}
