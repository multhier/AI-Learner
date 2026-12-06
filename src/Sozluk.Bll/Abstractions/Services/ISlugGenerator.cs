namespace Sozluk.Bll.Abstractions.Services;

public interface ISlugGenerator
{
    /// <summary>Başlığı sözlük kuralına göre normalize eder: küçük harf, tek boşluk, en fazla 100 karakter.</summary>
    string NormalizeTitle(string? title);

    /// <summary>URL'de kullanılacak ASCII slug üretir.</summary>
    string CreateSlug(string title);
}
