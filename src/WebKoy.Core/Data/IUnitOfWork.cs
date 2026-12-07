namespace WebKoy.Core.Data;

/// <summary>
/// Unit of Work: bir iş işlemi boyunca yapılan tüm değişiklikleri tek seferde kaydeder.
/// Repository'ler değişiklikleri yalnızca izler; veritabanına yazma kararı burada verilir.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);

    /// <summary>
    /// İşlemi tek bir veritabanı transaction'ı içinde çalıştırır. Hata olursa hiçbir değişiklik kalıcı olmaz.
    /// Geçici bağlantı hatalarında yeniden deneme stratejisine uyumludur.
    /// </summary>
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken ct = default);
}
