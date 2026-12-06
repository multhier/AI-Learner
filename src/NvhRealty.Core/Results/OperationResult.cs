namespace NvhRealty.Core.Results;

/// <summary>Bir servis işleminin başarılı olup olmadığını ve hata mesajlarını taşır.</summary>
public class OperationResult
{
    protected OperationResult(bool succeeded, IReadOnlyList<string> errors)
    {
        Succeeded = succeeded;
        Errors = errors;
    }

    public bool Succeeded { get; }
    public IReadOnlyList<string> Errors { get; }

    public static OperationResult Success() => new(true, Array.Empty<string>());
    public static OperationResult Failure(params string[] errors) => new(false, errors);
}

/// <summary>Başarılı olduğunda bir değer de döndüren işlem sonucu.</summary>
public sealed class OperationResult<T> : OperationResult
{
    private OperationResult(bool succeeded, T? value, IReadOnlyList<string> errors) : base(succeeded, errors) => Value = value;

    public T? Value { get; }

    public static OperationResult<T> Success(T value) => new(true, value, Array.Empty<string>());
    public static new OperationResult<T> Failure(params string[] errors) => new(false, default, errors);
}
