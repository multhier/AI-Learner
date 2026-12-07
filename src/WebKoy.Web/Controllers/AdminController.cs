using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebKoy.Bll.Common;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Web.Models.ViewModels;

namespace WebKoy.Web.Controllers;

[Authorize(Roles = Roles.Admin), Route("admin/[action]")]
public class AdminController(IModerationService moderation, IChatService chat) : AppController
{
    [HttpGet("/admin")]
    public async Task<IActionResult> Index(bool resolved = false)
    {
        ViewBag.Resolved = resolved;
        return View(await moderation.GetDashboardAsync(resolved));
    }

    [HttpPost]
    public async Task<IActionResult> Resolve(int id)
    {
        await moderation.ResolveReportAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Ban(string name, string? reason)
    {
        await moderation.BanAsync(name, reason);
        Flash($"{name} askıya alındı.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Unban(string name)
    {
        await moderation.UnbanAsync(name);
        Flash($"{name} yeniden etkin.");
        return RedirectToAction("Profile", "Sites", new { name });
    }

    /// <summary>Destek sohbetleri: kullanıcıların sağ alttaki panelden yazdığı mesajlar burada canlı (SignalR) görünür.</summary>
    [HttpGet("/admin/support/{id:int?}")]
    public async Task<IActionResult> Support(int? id) => View(new SupportViewModel
    {
        Conversations = await chat.ListConversationsAsync(),
        Selected = id is null ? null : await chat.GetThreadForStaffAsync(id.Value),
    });
}
