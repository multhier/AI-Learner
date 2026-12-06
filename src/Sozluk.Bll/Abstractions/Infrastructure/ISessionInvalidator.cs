namespace Sozluk.Bll.Abstractions.Infrastructure;

/// <summary>Bir yazarın açık oturumlarını geçersiz kılar (ör. uzaklaştırıldığında).</summary>
public interface ISessionInvalidator
{
    Task InvalidateAsync(int authorId, CancellationToken ct = default);
}
