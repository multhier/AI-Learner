using WebKoy.Core.Paging;

namespace WebKoy.Bll.Dtos;

public sealed record BrowseResultDto(PagedResult<SiteCardDto> Sites, BrowseQuery Query, IReadOnlyList<string> PopularTags);
