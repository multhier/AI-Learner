namespace Sozluk.Core.Abstractions;

/// <summary>
/// Unit of Work: bir iş kuralı kapsamındaki tüm değişiklikleri tek seferde (tek transaction) kaydeder.
/// Ömrü (ve alttaki bağlantı) DI kabı tarafından istek bazında yönetilir.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);

    Task<ITransaction> BeginTransactionAsync(CancellationToken ct = default);
}
