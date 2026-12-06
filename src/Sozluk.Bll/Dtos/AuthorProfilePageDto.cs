using Sozluk.Bll.Enums;
using Sozluk.Core.Paging;

namespace Sozluk.Bll.Dtos;

public sealed record AuthorProfilePageDto(AuthorProfileDto Profile, ProfileTab Tab, PagedResult<EntryDto> Entries);
