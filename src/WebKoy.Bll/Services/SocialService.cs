using WebKoy.Bll.Repositories;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Core.Exceptions;
using WebKoy.Model.Entities;
using WebKoy.Model.Enums;
using WebKoy.Model.Rules;

namespace WebKoy.Bll.Services;

public class SocialService(IAppUnitOfWork uow) : ISocialService
{
    public const int MaxCommentLength = 1000;

    private async Task<Site> FindSiteAsync(string name) =>
        await uow.Sites.GetByNameAsync(SiteNameRules.Normalize(name)) ?? throw new NotFoundException("Site bulunamadı.");

    public async Task<bool> ToggleFollowAsync(string userId, string siteName)
    {
        var site = await FindSiteAsync(siteName);
        if (site.OwnerId == userId) throw new BusinessException("Kendi sitenizi takip edemezsiniz.");
        var f = await uow.Follows.FindAsync(userId, site.Id);
        if (f is null) await uow.Follows.AddAsync(new Follow { UserId = userId, SiteId = site.Id });
        else uow.Follows.Remove(f);
        await uow.SaveChangesAsync();
        return f is null;
    }

    public async Task<bool> ToggleLikeAsync(string userId, string siteName)
    {
        var site = await FindSiteAsync(siteName);
        if (site.OwnerId == userId) throw new BusinessException("Kendi sitenizi beğenemezsiniz.");
        var l = await uow.Likes.FindAsync(userId, site.Id);
        if (l is null) await uow.Likes.AddAsync(new Like { UserId = userId, SiteId = site.Id });
        else uow.Likes.Remove(l);
        await uow.SaveChangesAsync();
        return l is null;
    }

    public async Task AddCommentAsync(string userId, string siteName, string? body)
    {
        var site = await FindSiteAsync(siteName);
        if (site.IsBanned) throw new NotFoundException("Site bulunamadı.");
        body = (body ?? "").Trim();
        if (body.Length == 0) throw new BusinessException("Yorum boş olamaz.");
        if (body.Length > MaxCommentLength) throw new BusinessException($"Yorum en fazla {MaxCommentLength} karakter olabilir.");
        await uow.Comments.AddAsync(new Comment { AuthorId = userId, SiteId = site.Id, Body = body });
        await uow.SaveChangesAsync();
    }

    /// <summary>Yorumu yazan kişi, sitenin sahibi ya da yönetici silebilir.</summary>
    public async Task DeleteCommentAsync(string userId, int commentId, bool isAdmin)
    {
        var c = await uow.Comments.GetWithSiteAsync(commentId);
        if (c is null || (!isAdmin && c.AuthorId != userId && c.Site.OwnerId != userId))
            throw new BusinessException("Bu yorumu silemezsiniz.", "forbidden");
        uow.Comments.Remove(c);
        await uow.SaveChangesAsync();
    }

    public async Task ReportAsync(string? reporterId, string siteName, ReportReason reason, string? details)
    {
        var site = await FindSiteAsync(siteName);
        details = string.IsNullOrWhiteSpace(details) ? null : details.Trim();
        if (details?.Length > 2000) throw new BusinessException("Açıklama en fazla 2000 karakter olabilir.");
        await uow.Reports.AddAsync(new Report { SiteId = site.Id, ReporterId = reporterId, Reason = reason, Details = details });
        await uow.SaveChangesAsync();
    }
}
