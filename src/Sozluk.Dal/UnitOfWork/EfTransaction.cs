using Microsoft.EntityFrameworkCore.Storage;
using Sozluk.Core.Abstractions;

namespace Sozluk.Dal.UnitOfWork;

/// <summary>EF Core transaction'ını Core'daki ITransaction sözleşmesine uyarlar (Adapter).</summary>
internal sealed class EfTransaction(IDbContextTransaction inner) : ITransaction
{
    public Task CommitAsync(CancellationToken ct = default) => inner.CommitAsync(ct);

    public Task RollbackAsync(CancellationToken ct = default) => inner.RollbackAsync(ct);

    public ValueTask DisposeAsync() => inner.DisposeAsync();
}
