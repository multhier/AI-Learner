using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Web.Extensions;
using Sozluk.Web.Formatting;

namespace Sozluk.Web.Controllers;

public class EntryController(
    IEntryService entries,
    IVoteService votes,
    IFavoriteService favorites,
    IReportService reports,
    IEntryFormatter formatter) : SozlukControllerBase
{
    private const int TopicPageSize = 10;

    [HttpGet("/entry/{id:int}")]
    public async Task<IActionResult> Show(int id, CancellationToken ct)
    {
        var result = await entries.GetAsync(id, AuthorId, ct);
        return result.Succeeded ? View(result.Value) : Failure(result);
    }

    /// <summary>Canlı güncellemede yeni gelen entry'nin HTML kartı (görüntüleyene göre oy/favori durumuyla).</summary>
    [HttpGet("/entry/{id:int}/kart")]
    public async Task<IActionResult> Card(int id, CancellationToken ct)
    {
        var result = await entries.GetAsync(id, AuthorId, ct);
        return result.Succeeded ? PartialView("_Entry", result.Value) : NotFound();
    }

    [Authorize, HttpPost("/entry/ekle")]
    public async Task<IActionResult> Create(int topicId, string content, CancellationToken ct)
    {
        var result = await entries.AddAsync(CurrentAuthorId, topicId, content, ct);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Message;
            TempData["Draft"] = content;
            return Redirect(Request.Headers.Referer.FirstOrDefault() ?? "/");
        }
        var entry = result.Value!;
        var page = await entries.GetPageOfAsync(entry.TopicId, TopicPageSize, ct);
        return Redirect($"{TopicUrl(entry.TopicSlug, entry.TopicId)}?p={page}#e{entry.Id}");
    }

    [Authorize, HttpGet("/entry/{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var result = await entries.GetAsync(id, AuthorId, ct);
        if (!result.Succeeded) return Failure(result);
        if (!result.Value!.IsMine && !User.IsModerator()) return View("Forbidden", "bu entry senin değil");
        return View(result.Value);
    }

    /// <summary>Hem satır içi (AJAX) hem klasik form düzenlemesini karşılar. Değişiklik SignalR ile herkese yayınlanır.</summary>
    [Authorize, HttpPost("/entry/{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id, string content, CancellationToken ct)
    {
        var result = await entries.UpdateAsync(CurrentAuthorId, id, content, ct);
        if (IsAjax)
        {
            if (!result.Succeeded) return Failure(result);
            var e = result.Value!;
            return Json(new { id = e.Id, raw = e.Content, html = formatter.FormatToString(e.Content), updatedAt = e.UpdatedAt });
        }
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Message;
            return Redirect($"/entry/{id}/duzenle");
        }
        return Redirect($"/entry/{id}");
    }

    [Authorize, HttpPost("/entry/{id:int}/sil")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await entries.DeleteAsync(CurrentAuthorId, id, ct);
        return result.Succeeded ? Redirect(TopicUrl(result.Value!.Slug, result.Value.Id)) : Failure(result);
    }

    [Authorize, HttpPost("/entry/{id:int}/oy")]
    public async Task<IActionResult> Vote(int id, short value, CancellationToken ct)
    {
        var result = await votes.VoteAsync(CurrentAuthorId, id, value, ct);
        return result.Succeeded
            ? Json(new { up = result.Value!.UpVotes, down = result.Value.DownVotes, mine = result.Value.MyVote })
            : Failure(result);
    }

    [Authorize, HttpPost("/entry/{id:int}/favori")]
    public async Task<IActionResult> Favorite(int id, CancellationToken ct)
    {
        var result = await favorites.ToggleAsync(CurrentAuthorId, id, ct);
        return result.Succeeded ? Json(new { count = result.Value!.Count, mine = result.Value.IsFavorite }) : Failure(result);
    }

    [Authorize, HttpPost("/entry/{id:int}/sikayet")]
    public async Task<IActionResult> Report(int id, string? reason, CancellationToken ct)
    {
        var result = await reports.ReportAsync(CurrentAuthorId, id, reason, ct);
        return result.Succeeded ? Json(new { ok = true }) : Failure(result);
    }
}
