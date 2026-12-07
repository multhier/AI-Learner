using WebKoy.Model.Entities;

namespace WebKoy.Bll.Dtos;

public sealed record SiteProfileDto(
    Site Site,
    string Url,
    int Followers,
    int Likes,
    bool IsFollowing,
    bool IsLiked,
    bool IsOwner,
    IReadOnlyList<string> Tags,
    IReadOnlyList<CommentDto> Comments);
