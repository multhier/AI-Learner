using Microsoft.AspNetCore.Mvc;
using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Web.Infrastructure;
using NvhRealty.Web.Models.ViewModels;

namespace NvhRealty.Web.Controllers;

/// <summary>İletişim, Kariyer (Interview Application) ve "List With Us" (owners) formları.</summary>
public class FormsController : Controller
{
    private readonly IInquiryService _inquiries;
    private readonly IContentPageService _pages;

    public FormsController(IInquiryService inquiries, IContentPageService pages)
    {
        _inquiries = inquiries;
        _pages = pages;
    }

    private static bool IsBot(BotProtectedForm f) => !string.IsNullOrEmpty(f.Website);

    [HttpGet("contact")]
    public IActionResult Contact() => View(new ContactFormModel());

    [HttpPost("contact"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactFormModel model, CancellationToken ct)
    {
        var returnUrl = model.ReturnUrl is { } r && Url.IsLocalUrl(r) ? r : null;
        if (!ModelState.IsValid)
        {
            if (returnUrl is null) return View(model);
            TempData["Error"] = "Lütfen formdaki zorunlu alanları doldurun.";
            return LocalRedirect(returnUrl);
        }

        if (!IsBot(model))
            await _inquiries.SubmitContactAsync(new ContactRequest(model.Name, model.Email, model.Phone, model.Message, model.AgentId, model.ListingId), ct);

        TempData["Success"] = "Mesajınız alındı. En kısa sürede size dönüş yapacağız.";
        return returnUrl is null ? RedirectToAction(nameof(Contact)) : LocalRedirect(returnUrl);
    }

    [HttpGet("owners")]
    public async Task<IActionResult> Owners(CancellationToken ct)
    {
        ViewBag.Page = await _pages.GetBySlugAsync("owners", ct);
        return View(new OwnerFormModel());
    }

    [HttpPost("owners"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Owners(OwnerFormModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Page = await _pages.GetBySlugAsync("owners", ct);
            return View(model);
        }
        if (!IsBot(model))
            await _inquiries.SubmitOwnerAsync(new OwnerRequest(model.Name, model.Email, model.Phone, model.PropertyAddress, model.ListingType, model.Message), ct);
        TempData["Success"] = "Talebiniz alındı. Danışmanlarımız mülkünüzle ilgili sizinle iletişime geçecek.";
        return RedirectToAction(nameof(Owners));
    }

    [HttpGet("careers")]
    public async Task<IActionResult> Careers(CancellationToken ct)
    {
        ViewBag.Page = await _pages.GetBySlugAsync("careers", ct);
        return View(new CareerFormModel());
    }

    [HttpPost("careers"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Careers(CareerFormModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Page = await _pages.GetBySlugAsync("careers", ct);
            return View(model);
        }
        if (!IsBot(model))
            await _inquiries.SubmitCareerAsync(new CareerRequest(model.FirstName, model.LastName, model.Email, model.Phone, model.LicenseStatus, model.Message), ct);
        TempData["Success"] = "Başvurunuz alındı. Teşekkür ederiz!";
        return RedirectToAction(nameof(Careers));
    }
}
