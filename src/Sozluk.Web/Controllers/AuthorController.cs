using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Enums;

namespace Sozluk.Web.Controllers;

public class AuthorController(IAuthorService authors) : SozlukControllerBase
{
    /// <summary>/yazar/{nick}?tab=entryler|favoriler|begenilenler</summary>
    [HttpGet("/yazar/{nick}")]
    public async Task<IActionResult> Profile(string nick, string? tab = null, int p = 1, CancellationToken ct = default)
    {
        var profileTab = tab switch { "favoriler" => ProfileTab.Favorites, "begenilenler" => ProfileTab.Best, _ => ProfileTab.Entries };
        var result = await authors.GetProfileAsync(nick, profileTab, p, AuthorId, ct);
        return result.Succeeded ? View(result.Value) : Failure(result);
    }

    [Authorize, HttpGet("/ayarlar")]
    public async Task<IActionResult> Settings(CancellationToken ct)
    {
        var result = await authors.GetOwnProfileAsync(CurrentAuthorId, ct);
        return result.Succeeded ? View(result.Value) : Failure(result);
    }

    [Authorize, HttpPost("/ayarlar")]
    public async Task<IActionResult> Settings(string? bio, CancellationToken ct)
    {
        var result = await authors.UpdateBioAsync(CurrentAuthorId, bio, ct);
        TempData[result.Succeeded ? "Info" : "Error"] = result.Succeeded ? "kaydedildi" : result.Message;
        return Redirect("/ayarlar");
    }
}
