using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Model.Enums;
using NvhRealty.Web.Models;
using NvhRealty.Web.Models.ViewModels;

namespace NvhRealty.Web.Controllers;

public class HomeController : Controller
{
    private readonly IListingService _listings;
    private readonly IAgentService _agents;

    public HomeController(IListingService listings, IAgentService agents)
    {
        _listings = listings;
        _agents = agents;
    }

    [HttpGet("/")]
    public async Task<IActionResult> Index(CancellationToken ct) => View(new HomeViewModel
    {
        FeaturedAgent = await _agents.GetFeaturedAsync(ct),
        LatestSales = await _listings.GetLatestAsync(ListingType.Sale, 3, ct),
        LatestRentals = await _listings.GetLatestAsync(ListingType.Rental, 3, ct)
    });

    /// <summary>Okubeni: projenin adım adım nasıl yapıldığını anlatan sayfa.</summary>
    [HttpGet("/okubeni")]
    public IActionResult Okubeni() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    [HttpGet("/home/statuscode")]
    public IActionResult HttpStatus(int code)
    {
        Response.StatusCode = code;
        ViewBag.Code = code;
        return View("StatusCode");
    }
}
