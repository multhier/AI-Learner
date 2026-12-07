namespace WebKoy.Core.Data;

/// <summary>
/// Tüm repository'lerin ortak, genel amaçlı işlemleri. Sorgu ayrıntıları (filtreleme, sayfalama)
/// her entity'nin kendi repository arayüzünde, ihtiyaç duyulan kadar tanımlanır (Interface Segregation).
/// </summary>
public interface IRepository<TEntity> where TEntity : class
{
    /// <summary>Birincil anahtar(lar) ile bulur; bileşik anahtarlarda değerleri sırasıyla verin.</summary>
    Task<TEntity?> FindAsync(params object[] keyValues);

    Task AddAsync(TEntity entity, CancellationToken ct = default);
    void Remove(TEntity entity);
    void RemoveRange(IEnumerable<TEntity> entities);
}
