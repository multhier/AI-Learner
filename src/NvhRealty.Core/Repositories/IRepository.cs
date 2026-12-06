using NvhRealty.Core.Entities;

namespace NvhRealty.Core.Repositories;

/// <summary>
/// Genel amaçlı repository. Değişiklikler hemen veritabanına yazılmaz;
/// <see cref="UnitOfWork.IUnitOfWork.SaveChangesAsync"/> çağrılınca tek işlemde kaydedilir.
/// </summary>
public interface IRepository<TEntity> : IReadRepository<TEntity> where TEntity : class, IEntity
{
    Task AddAsync(TEntity entity, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct = default);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    void RemoveRange(IEnumerable<TEntity> entities);
}
