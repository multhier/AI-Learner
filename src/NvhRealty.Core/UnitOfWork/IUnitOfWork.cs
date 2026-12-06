using NvhRealty.Core.Entities;
using NvhRealty.Core.Repositories;

namespace NvhRealty.Core.UnitOfWork;

/// <summary>
/// Unit of Work: bir iş adımındaki tüm repository değişikliklerini tek bir veritabanı işleminde kaydeder.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>Özel repository'si olmayan varlıklar için genel repository.</summary>
    IRepository<TEntity> Repository<TEntity>() where TEntity : class, IEntity;

    Task<int> SaveChangesAsync(CancellationToken ct = default);

    /// <summary>Verilen işi tek bir veritabanı transaction'ı içinde çalıştırır; hata olursa geri alır.</summary>
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken ct = default);
}
