using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NvhRealty.Core.Entities;
using NvhRealty.Core.Repositories;
using NvhRealty.Dal.Context;

namespace NvhRealty.Dal.Repositories;

/// <summary>
/// Genel EF Core repository'si. SaveChanges çağırmaz; kaydetme Unit of Work'ün işidir.
/// Özel sorgular bu sınıftan türeyen repository'lerde yazılır (Open/Closed).
/// </summary>
public class Repository<TEntity> : IRepository<TEntity> where TEntity : class, IEntity
{
    protected readonly AppDbContext Db;
    protected readonly DbSet<TEntity> Set;

    public Repository(AppDbContext db)
    {
        Db = db;
        Set = db.Set<TEntity>();
    }

    public virtual Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(e => e.Id == id, ct);

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().ToListAsync(ct);

    public virtual async Task<IReadOnlyList<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default) =>
        await Set.Where(predicate).ToListAsync(ct);

    public virtual Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(predicate, ct);

    public virtual Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default) =>
        Set.AnyAsync(predicate, ct);

    public virtual Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken ct = default) =>
        predicate is null ? Set.CountAsync(ct) : Set.CountAsync(predicate, ct);

    public virtual async Task AddAsync(TEntity entity, CancellationToken ct = default) => await Set.AddAsync(entity, ct);

    public virtual Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct = default) => Set.AddRangeAsync(entities, ct);

    public virtual void Update(TEntity entity)
    {
        // Aynı Id ile zaten izlenen bir kopya varsa değerleri ona aktar (çift izleme hatasını önler).
        var tracked = Set.Local.FirstOrDefault(e => e.Id == entity.Id);
        if (tracked is not null && !ReferenceEquals(tracked, entity))
            Db.Entry(tracked).CurrentValues.SetValues(entity);
        else
            Set.Update(entity);
    }

    public virtual void Remove(TEntity entity) => Set.Remove(entity);

    public virtual void RemoveRange(IEnumerable<TEntity> entities) => Set.RemoveRange(entities);
}
