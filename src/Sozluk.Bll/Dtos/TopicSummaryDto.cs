namespace Sozluk.Bll.Dtos;

/// <summary>Listelerde (gündem, arama) gösterilen kısa başlık bilgisi.</summary>
public sealed record TopicSummaryDto(int Id, string Title, string Slug, int Count);
