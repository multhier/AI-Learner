namespace WebKoy.Bll.Dtos;

/// <summary>API /info yanıtı (Neocities ile aynı alanlar).</summary>
public sealed record SiteInfoDto(string Sitename, long Views, long Hits, DateTime CreatedAt, DateTime? LastUpdated, IReadOnlyList<string> Tags);
