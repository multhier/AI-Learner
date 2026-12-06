using Sozluk.Model.Enums;

namespace Sozluk.Bll.Dtos;

public sealed record AuthorProfileDto(
    int Id, string Nick, AuthorRole Role, string? Bio, bool IsBanned, DateTime CreatedAt,
    int EntryCount, int TopicCount, int TotalUpVotes);
