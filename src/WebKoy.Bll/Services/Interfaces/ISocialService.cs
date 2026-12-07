using WebKoy.Model.Enums;

namespace WebKoy.Bll.Services.Interfaces;

/// <summary>Takip, beğeni, yorum ve şikayet.</summary>
public interface ISocialService
{
    Task<bool> ToggleFollowAsync(string userId, string siteName);
    Task<bool> ToggleLikeAsync(string userId, string siteName);
    Task AddCommentAsync(string userId, string siteName, string? body);
    Task DeleteCommentAsync(string userId, int commentId, bool isAdmin);
    Task ReportAsync(string? reporterId, string siteName, ReportReason reason, string? details);
}
