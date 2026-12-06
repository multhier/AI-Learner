using Microsoft.AspNetCore.Mvc;
using Sozluk.Bll.Abstractions.Services;

namespace Sozluk.Web.Controllers;

/// <summary>Sohbet panelinin ilk yüklemesi (geçmiş mesajlar). Canlı akış ChatHub üzerinden gelir.</summary>
public class ChatController(IChatService chat) : SozlukControllerBase
{
    [HttpGet("/api/sohbet")]
    public async Task<IActionResult> Recent(CancellationToken ct) => Json(await chat.GetRecentAsync(ct));
}
