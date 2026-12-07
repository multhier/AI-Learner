using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using WebKoy.Bll.Common;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Services.Interfaces;

namespace WebKoy.Web.Hubs;

/// <summary>
/// Canlı dosya düzenleme. Aynı siteyi açık tutan tüm sekmeler "site:{id}" grubundadır.
/// Kaydetme SignalR üzerinden yapılır; diğer sekmelere FileSaved(path, sha1, connectionId) gider,
/// önizleme kendini yeniler. Sürüm (sha1) uyuşmazsa çakışma bildirilir ve üzerine yazılmaz.
/// </summary>
[Authorize]
public class EditorHub(ISiteService sites, ISiteFileService files) : Hub
{
    public static string SiteGroup(int siteId) => $"site:{siteId}";

    public sealed record SaveResponse(bool Ok, string? Sha1, string? Storage, string? Error, bool Conflict);

    private string UserId => Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task JoinSite()
    {
        var site = await sites.GetRequiredByOwnerAsync(UserId);
        await Groups.AddToGroupAsync(Context.ConnectionId, SiteGroup(site.Id));
    }

    public Task<TextFileDto> Load(string path) => HubErrors.Guard(async () =>
    {
        var site = await sites.GetRequiredByOwnerAsync(UserId);
        return await files.ReadTextAsync(site.Id, path);
    });

    public async Task<SaveResponse> Save(string path, string content, string? baseSha1)
    {
        var site = await sites.GetRequiredByOwnerAsync(UserId);
        try
        {
            var r = await files.SaveTextAsync(site, path, content, expectedSha1: string.IsNullOrEmpty(baseSha1) ? null : baseSha1);
            if (r.Changed)
                await Clients.OthersInGroup(SiteGroup(site.Id)).SendAsync("FileSaved", r.Path, r.Sha1, Context.ConnectionId);
            return new SaveResponse(true, r.Sha1, Format.Bytes(r.SiteStorageBytes), null, false);
        }
        catch (Core.Exceptions.BusinessException ex)
        {
            return new SaveResponse(false, null, null, ex.Message, ex.ErrorType == "conflict");
        }
    }
}
