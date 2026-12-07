using WebKoy.Bll.Dtos;
using WebKoy.Bll.Repositories;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Core.Exceptions;
using WebKoy.Model.Rules;

namespace WebKoy.Bll.Services;

public class ModerationService(IAppUnitOfWork uow, ISiteHostingService hosting) : IModerationService
{
    public async Task<AdminDashboardDto> GetDashboardAsync(bool resolved) => new(
        await uow.Sites.CountAsync(includeBanned: true),
        await uow.Sites.CountBannedAsync(),
        await uow.ChatConversations.CountUnreadByStaffAsync(),
        await uow.Reports.ListAsync(resolved, 200));

    public async Task ResolveReportAsync(int reportId)
    {
        var r = await uow.Reports.FindAsync(reportId) ?? throw new NotFoundException("Şikayet bulunamadı.");
        r.Resolved = true;
        await uow.SaveChangesAsync();
    }

    public async Task BanAsync(string siteName, string? reason)
    {
        var site = await uow.Sites.GetByNameAsync(SiteNameRules.Normalize(siteName)) ?? throw new NotFoundException("Site bulunamadı.");
        site.IsBanned = true;
        site.BanReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        foreach (var r in await uow.Reports.GetOpenForSiteAsync(site.Id)) r.Resolved = true;
        await uow.SaveChangesAsync();
        hosting.Invalidate(site.Name);
    }

    public async Task UnbanAsync(string siteName)
    {
        var site = await uow.Sites.GetByNameAsync(SiteNameRules.Normalize(siteName)) ?? throw new NotFoundException("Site bulunamadı.");
        site.IsBanned = false;
        site.BanReason = null;
        await uow.SaveChangesAsync();
        hosting.Invalidate(site.Name);
    }
}
