using System.Linq.Expressions;
using Sozluk.Core.Entities;

namespace Sozluk.Core.Abstractions;

/// <summary>
/// Genel repository sözleşmesi. Sorgular materyalize edilmiş sonuç döner;
/// böylece üst katmanlar EF Core'a (IQueryable + ToListAsync) bağımlı olmaz.
/// </summary>
public interface IRepository<TEntity> where TEntity : class, IEntity
{
    Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task AddAsync(TEntity entity, CancellationToken ct = default);

    void Update(TEntity entity);

    void Remove(TEntity entity);
}
