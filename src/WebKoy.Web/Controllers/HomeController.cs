using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Web.Models.ViewModels;

namespace WebKoy.Web.Controllers;

public class HomeController(IBrowseService browse) : AppController
{
    public async Task<IActionResult> Index() => View(await browse.GetHomeAsync());

    [Route("browse")]
    public async Task<IActionResult> Browse(string? sort = null, string? tag = null, string? q = null, int page = 1) =>
        View(BrowseViewModel.From(await browse.BrowseAsync(sort, tag, q, page)));

    [Route("developers")]
    public IActionResult Developers() => View();

    [Route("terms")]
    public IActionResult Terms() => View();

    /// <summary>Projenin adım adım nasıl yapıldığını anlatan sayfa.</summary>
    [Route("okubeni")]
    public IActionResult Okubeni() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
