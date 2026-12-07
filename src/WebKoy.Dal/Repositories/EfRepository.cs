using Microsoft.EntityFrameworkCore;
using WebKoy.Core.Data;
using WebKoy.Dal.Context;

namespace WebKoy.Dal.Repositories;

/// <summary>Ortak CRUD işlemleri. Değişiklikler burada kaydedilmez; Unit of Work kaydeder.</summary>
public class EfRepository<TEntity>(AppDbContext db) : IRepository<TEntity> where TEntity : class
{
    protected AppDbContext Db { get; } = db;
    protected DbSet<TEntity> Set => Db.Set<TEntity>();

    public async Task<TEntity?> FindAsync(params object[] keyValues) => await Set.FindAsync(keyValues);
    public async Task AddAsync(TEntity entity, CancellationToken ct = default) => await Set.AddAsync(entity, ct);
    public void Remove(TEntity entity) => Set.Remove(entity);
    public void RemoveRange(IEnumerable<TEntity> entities) => Set.RemoveRange(entities);
}
