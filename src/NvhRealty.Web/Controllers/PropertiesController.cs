using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Model.Enums;
using NvhRealty.Web.Infrastructure;
using NvhRealty.Web.Models.ViewModels;

namespace NvhRealty.Web.Controllers;

/// <summary>
/// İlanlar. Menüdeki "Properties" alt başlıklarının karşılığı:
/// Sales, Rentals, Commercial, Open House, Short Term.
/// Controller yalnızca HTTP ile ilgilenir; arama kuralları Bll'deki IListingService'tedir.
/// </summary>
[Route("properties")]
public class PropertiesController : Controller
{
    private readonly IListingService _listings;
    private readonly IFavoriteService _favorites;
    private readonly IInquiryService _inquiries;

    public PropertiesController(IListingService listings, IFavoriteService favorites, IInquiryService inquiries)
    {
        _listings = listings;
        _favorites = favorites;
        _inquiries = inquiries;
    }

    [HttpGet("")]
    public Task<IActionResult> Index([FromQuery] ListingSearchQuery q, CancellationToken ct) =>
        Run(q, q.Type == ListingType.Rental ? "Kiralık İlanlar" : q.Type == ListingType.Sale ? "Satılık İlanlar" : "Tüm İlanlar", ct);

    [HttpGet("sales")]
    public Task<IActionResult> Sales([FromQuery] ListingSearchQuery q, CancellationToken ct) { q.Type = ListingType.Sale; return Run(q, "Satılık İlanlar", ct); }

    [HttpGet("rentals")]
    public Task<IActionResult> Rentals([FromQuery] ListingSearchQuery q, CancellationToken ct) { q.Type = ListingType.Rental; return Run(q, "Kiralık İlanlar", ct); }

    [HttpGet("commercial")]
    public Task<IActionResult> Commercial([FromQuery] ListingSearchQuery q, CancellationToken ct) { q.Commercial = true; return Run(q, "Ticari Gayrimenkul", ct); }

    [HttpGet("open-house")]
    public Task<IActionResult> OpenHouse([FromQuery] ListingSearchQuery q, CancellationToken ct) { q.OpenHouse = true; q.Mls = false; return Run(q, "Açık Ev Günleri", ct); }

    [HttpGet("short-term")]
    public Task<IActionResult> ShortTerm([FromQuery] ListingSearchQuery q, CancellationToken ct) { q.Type = ListingType.Rental; q.ShortTerm = true; return Run(q, "Kısa Dönem Kiralık", ct); }

    private async Task<IActionResult> Run(ListingSearchQuery q, string heading, CancellationToken ct)
    {
        q.Page = Math.Max(1, q.Page);
        q.PageSize = q.View == "map" ? 200 : Math.Clamp(q.PageSize, 6, 48);
        var result = await _listings.SearchAsync(q, ct);
        return View("Index", new ListingSearchResult
        {
            Query = q,
            Items = result.Items,
            TotalCount = result.TotalCount,
            Areas = await _listings.GetAreasWithNeighborhoodsAsync(ct),
            Heading = heading
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var listing = await _listings.GetDetailsAsync(id, ct);
        if (listing is null) return NotFound();

        var userId = User.UserId();
        return View(new ListingDetailsViewModel
        {
            Listing = listing,
            Similar = await _listings.GetSimilarAsync(listing, 3, ct),
            IsFavorite = userId != null && await _favorites.IsFavoriteAsync(userId, id, ct),
            Contact = new ContactFormModel
            {
                ListingId = id,
                AgentId = listing.AgentId,
                Message = $"{listing.DisplayTitle} ilanı hakkında bilgi almak istiyorum.",
                ReturnUrl = Url.Action(nameof(Details), new { id })
            }
        });
    }

    [Authorize, HttpPost("{id:int}/favorite"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFavorite(int id, CancellationToken ct)
    {
        var result = await _favorites.ToggleAsync(User.UserId()!, id, ct);
        if (!result.Succeeded) return NotFound();
        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>"Create Alert": mevcut aramayı e-posta uyarısı olarak kaydeder.</summary>
    [HttpPost("alert"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAlert(AlertFormModel model, CancellationToken ct)
    {
        var result = ModelState.IsValid
            ? await _inquiries.CreateAlertAsync(model.Email, model.QueryString, User.UserId(), ct)
            : null;
        if (result?.Succeeded == true) TempData["Success"] = "Teşekkürler! Arama uyarınız oluşturuldu.";
        else TempData["Error"] = "Uyarı oluşturmak için geçerli bir e-posta girin.";

        var back = model.QueryString.StartsWith('/') && !model.QueryString.StartsWith("//") ? model.QueryString : "/properties";
        return LocalRedirect(back);
    }
}
