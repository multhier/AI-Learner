namespace Sozluk.Bll.Abstractions.Infrastructure;

/// <summary>Uygulama açılışında veritabanını oluşturur/günceller ve örnek veriyi ekler.</summary>
public interface IDatabaseInitializer
{
    Task InitializeAsync(CancellationToken ct = default);
}
