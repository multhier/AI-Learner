using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Model.Enums;

namespace Sozluk.Web.Controllers;

/// <summary>Yetki kontrolü veritabanındaki role göre Bll'de yapılır (claim'ler yalnızca menüyü göstermek için).</summary>
[Authorize]
public class ModerationController(IModerationService moderation) : SozlukControllerBase
{
    [HttpGet("/mod")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var result = await moderation.GetDashboardAsync(CurrentAuthorId, ct);
        return result.Succeeded ? View(result.Value) : Failure(result);
    }

    [HttpPost("/mod/sikayet/{id:int}/kapat")]
    public async Task<IActionResult> Resolve(int id, bool deleteEntry, CancellationToken ct)
    {
        var result = await moderation.ResolveReportAsync(CurrentAuthorId, id, deleteEntry, ct);
        return result.Succeeded ? Redirect("/mod") : Failure(result);
    }

    [HttpPost("/mod/yazar/{nick}/rol")]
    public async Task<IActionResult> SetRole(string nick, AuthorRole role, CancellationToken ct)
    {
        var result = await moderation.SetRoleAsync(CurrentAuthorId, nick, role, ct);
        return result.Succeeded ? Redirect(Request.Headers.Referer.FirstOrDefault() ?? "/mod") : Failure(result);
    }

    [HttpPost("/mod/yazar/{nick}/ban")]
    public async Task<IActionResult> ToggleBan(string nick, CancellationToken ct)
    {
        var result = await moderation.ToggleBanAsync(CurrentAuthorId, nick, ct);
        return result.Succeeded ? Redirect(Request.Headers.Referer.FirstOrDefault() ?? "/mod") : Failure(result);
    }
}
