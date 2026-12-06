using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Sozluk.Core.Abstractions;
using Sozluk.Core.Entities;
using Sozluk.Dal.Context;

namespace Sozluk.Dal.Repositories;

/// <summary>Genel EF Core repository'si. SaveChanges çağırmaz; kaydetme Unit of Work'ün işidir.</summary>
public class EfRepository<TEntity>(SozlukDbContext db) : IRepository<TEntity> where TEntity : class, IEntity
{
    protected SozlukDbContext Db { get; } = db;

    protected DbSet<TEntity> Set => Db.Set<TEntity>();

    public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(e => e.Id == id, ct);

    public Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(predicate, ct);

    public async Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default) =>
        await Set.Where(predicate).ToListAsync(ct);

    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default) =>
        Set.AnyAsync(predicate, ct);

    public Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default) =>
        Set.CountAsync(predicate, ct);

    public async Task AddAsync(TEntity entity, CancellationToken ct = default) => await Set.AddAsync(entity, ct);

    public void Update(TEntity entity) => Set.Update(entity);

    public void Remove(TEntity entity) => Set.Remove(entity);
}
