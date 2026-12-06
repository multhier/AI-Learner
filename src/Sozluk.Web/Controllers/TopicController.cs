using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Enums;

namespace Sozluk.Web.Controllers;

public class TopicController(ITopicService topics, ISearchService search) : SozlukControllerBase
{
    /// <summary>/baslik/{slug}--{id}?a=nice|bugun&amp;yazar=nick&amp;p=2</summary>
    [HttpGet("/baslik/{slug}--{id:int}")]
    public async Task<IActionResult> Show(string slug, int id, int p = 1, string? a = null, string? yazar = null, CancellationToken ct = default)
    {
        var sort = a switch { "nice" => EntrySort.Best, "bugun" => EntrySort.Today, _ => EntrySort.Chronological };
        var result = await topics.GetPageAsync(id, p, sort, yazar, AuthorId, ct);
        if (!result.Succeeded) return Failure(result);

        var page = result.Value!;
        if (slug != page.Topic.Slug) return RedirectPermanent(TopicUrl(page.Topic.Slug, id));
        return View(page);
    }

    [HttpGet("/ara")]
    public async Task<IActionResult> Search(string? q, string? mode = null, CancellationToken ct = default)
    {
        var outcome = await search.SearchAsync(q, mode == "liste", AuthorId, ct);
        return outcome.Kind switch
        {
            SearchOutcomeKind.Empty => Redirect("/"),
            SearchOutcomeKind.Topic => Redirect(TopicUrl(outcome.TargetSlug!, outcome.TargetId!.Value)),
            SearchOutcomeKind.Author => Redirect($"/yazar/{Uri.EscapeDataString(outcome.TargetSlug!)}"),
            SearchOutcomeKind.Entry => Redirect($"/entry/{outcome.TargetId}"),
            _ => View(outcome)
        };
    }

    [Authorize, HttpPost("/baslik/ac")]
    public async Task<IActionResult> Create(string title, string content, CancellationToken ct)
    {
        var result = await topics.CreateAsync(CurrentAuthorId, title, content, ct);
        return result.Succeeded
            ? Redirect(TopicUrl(result.Value!.Slug, result.Value.Id))
            : BackWithError($"/ara?q={Uri.EscapeDataString(title ?? "")}&mode=liste", result);
    }

    [Authorize, HttpPost("/baslik/{id:int}/kilit")]
    public async Task<IActionResult> ToggleLock(int id, CancellationToken ct)
    {
        var result = await topics.ToggleLockAsync(CurrentAuthorId, id, ct);
        return result.Succeeded ? Redirect(TopicUrl(result.Value!.Slug, id)) : Failure(result);
    }
}
