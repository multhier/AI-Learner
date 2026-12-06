using Microsoft.AspNetCore.Mvc;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Web.Models;

namespace Sozluk.Web.Controllers;

public class HomeController(IFeedService feed) : SozlukControllerBase
{
    [HttpGet("/")]
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(new EntryListViewModel { Heading = "bugünün en beğenilenleri", Entries = await feed.GetTodayBestAsync(AuthorId, ct) });

    [HttpGet("/dunun-en-begenilenleri")]
    public async Task<IActionResult> Best(CancellationToken ct) =>
        View("Index", new EntryListViewModel { Heading = "dünün en beğenilen entry'leri", Entries = await feed.GetYesterdayBestAsync(AuthorId, ct) });

    [HttpGet("/rastgele")]
    public async Task<IActionResult> Random(CancellationToken ct) =>
        await feed.GetRandomEntryIdAsync(ct) is int id ? Redirect($"/entry/{id}") : Redirect("/");

    /// <summary>Projenin nasıl geliştirildiğini adım adım anlatan sayfa (Bootstrap accordion).</summary>
    [HttpGet("/okubeni")]
    public IActionResult Okubeni() => View();

    [HttpGet("/hata")]
    public IActionResult Error() => View(new ErrorViewModel());
}
