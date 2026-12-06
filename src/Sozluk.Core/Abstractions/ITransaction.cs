namespace Sozluk.Core.Abstractions;

/// <summary>Birden fazla SaveChanges çağrısını tek atomik işlemde toplamak için.</summary>
public interface ITransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken ct = default);

    Task RollbackAsync(CancellationToken ct = default);
}
