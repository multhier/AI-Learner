using Sozluk.Model.Enums;

namespace Sozluk.Bll.Dtos;

/// <summary>Ekranda gösterilen entry; görüntüleyen yazarın oy/favori bilgisini de taşır.</summary>
public sealed record EntryDto(
    int Id, int TopicId, string TopicTitle, string TopicSlug,
    int AuthorId, string AuthorNick, AuthorRole AuthorRole, string Content,
    DateTime CreatedAt, DateTime? UpdatedAt,
    int UpVotes, int DownVotes, int FavoriteCount,
    short MyVote, bool IsMyFavorite, bool IsMine, int? Number = null);
