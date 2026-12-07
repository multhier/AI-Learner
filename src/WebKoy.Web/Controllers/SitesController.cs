using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Web.Models.ViewModels;

namespace WebKoy.Web.Controllers;

/// <summary>Panel tarafındaki herkese açık site profili: istatistik, takip, beğeni, yorum, şikayet.</summary>
[Route("site/{name}/[action]")]
public class SitesController(ISiteService sites, ISocialService social) : AppController
{
    [HttpGet("/site/{name}")]
    public async Task<IActionResult> Profile(string name)
    {
        var profile = await sites.GetProfileAsync(name, UserId, IsAdmin);
        return profile is null ? NotFound() : View(profile);
    }

    [HttpPost, Authorize, EnableRateLimiting("write")]
    public async Task<IActionResult> Follow(string name)
    {
        await TryRun(() => social.ToggleFollowAsync(RequiredUserId, name));
        return RedirectToAction(nameof(Profile), new { name });
    }

    [HttpPost, Authorize, EnableRateLimiting("write")]
    public async Task<IActionResult> Like(string name)
    {
        await TryRun(() => social.ToggleLikeAsync(RequiredUserId, name));
        return RedirectToAction(nameof(Profile), new { name });
    }

    [HttpPost, Authorize, EnableRateLimiting("write")]
    public async Task<IActionResult> Comment(string name, string body)
    {
        await TryRun(() => social.AddCommentAsync(RequiredUserId, name, body));
        return RedirectToAction(nameof(Profile), new { name });
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> DeleteComment(string name, int id)
    {
        await TryRun(() => social.DeleteCommentAsync(RequiredUserId, id, IsAdmin));
        return RedirectToAction(nameof(Profile), new { name });
    }

    [HttpPost, EnableRateLimiting("auth")]
    public async Task<IActionResult> Report(string name, ReportInputModel input)
    {
        if (await TryRun(() => social.ReportAsync(UserId, name, input.Reason, input.Details)))
            Flash("Şikayetiniz alındı, teşekkürler. Ekibimiz inceleyecek.");
        return RedirectToAction(nameof(Profile), new { name });
    }
}
