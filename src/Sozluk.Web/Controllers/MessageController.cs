using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sozluk.Bll.Abstractions.Services;

namespace Sozluk.Web.Controllers;

[Authorize]
public class MessageController(IMessageService messages) : SozlukControllerBase
{
    [HttpGet("/mesaj")]
    public async Task<IActionResult> Index(CancellationToken ct) => View(await messages.GetConversationsAsync(CurrentAuthorId, ct));

    [HttpGet("/mesaj/{nick}")]
    public async Task<IActionResult> Thread(string nick, CancellationToken ct)
    {
        var result = await messages.GetThreadAsync(CurrentAuthorId, nick, ct);
        return result.Succeeded ? View(result.Value) : Failure(result);
    }

    [HttpPost("/mesaj/{nick}")]
    public async Task<IActionResult> Send(string nick, string body, CancellationToken ct)
    {
        var result = await messages.SendAsync(CurrentAuthorId, nick, body, ct);
        if (!result.Succeeded) TempData["Error"] = result.Message;
        return Redirect($"/mesaj/{Uri.EscapeDataString(nick)}");
    }

    [HttpPost("/mesaj/duzenle/{id:int}")]
    public async Task<IActionResult> Edit(int id, string body, CancellationToken ct)
    {
        var result = await messages.EditAsync(CurrentAuthorId, id, body, ct);
        return result.Succeeded ? Json(result.Value) : Failure(result);
    }

    /// <summary>Sohbet panelindeki özel konuşma sekmesi için JSON.</summary>
    [HttpGet("/api/mesaj/{nick}")]
    public async Task<IActionResult> ThreadJson(string nick, CancellationToken ct)
    {
        var result = await messages.GetThreadAsync(CurrentAuthorId, nick, ct);
        return result.Succeeded ? Json(result.Value) : Failure(result);
    }

    [HttpGet("/api/mesaj")]
    public async Task<IActionResult> ConversationsJson(CancellationToken ct) =>
        Json(await messages.GetConversationsAsync(CurrentAuthorId, ct));
}
