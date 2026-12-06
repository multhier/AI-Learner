using Sozluk.Bll.Enums;
using Sozluk.Core.Paging;

namespace Sozluk.Bll.Dtos;

public sealed record TopicPageDto(TopicDto Topic, PagedResult<EntryDto> Entries, EntrySort Sort, string? AuthorFilter);
