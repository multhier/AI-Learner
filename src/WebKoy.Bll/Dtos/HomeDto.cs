namespace WebKoy.Bll.Dtos;

public sealed record HomeDto(IReadOnlyList<SiteCardDto> Recent, int SiteCount);
