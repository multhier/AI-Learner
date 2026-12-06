using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Core.Abstractions;
using NvhRealty.Model.Entities;
using NvhRealty.Web.Infrastructure;

namespace NvhRealty.Web.Areas.Admin.Controllers;

public class AgentsController : AdminControllerBase
{
    private readonly IAgentService _agents;
    private readonly IFileStorage _files;
    public AgentsController(IAgentService agents, IFileStorage files) { _agents = agents; _files = files; }

    public async Task<IActionResult> Index(CancellationToken ct) => View(await _agents.GetAllAsync(ct));

    public IActionResult Create() => View("Edit", new Agent());

    public async Task<IActionResult> Edit(int id, CancellationToken ct) =>
        await _agents.GetByIdAsync(id, ct) is { } a ? View(a) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Save(Agent model, IFormFile? photo, CancellationToken ct)
    {
        ModelState.Remove(nameof(Agent.Listings));
        ModelState.Remove(nameof(Agent.Testimonials));
        try
        {
            if (await _files.SaveImageAsync(photo, "agents", ct) is string url) model.PhotoUrl = url;
        }
        catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }

        if (ModelState.IsValid)
        {
            var result = await _agents.SaveAsync(model, ct);
            if (result.Succeeded) { Flash("Danışman kaydedildi."); return RedirectToAction(nameof(Index)); }
            ModelState.AddErrors(result);
        }
        return View("Edit", model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if ((await _agents.DeleteAsync(id, ct)).Succeeded) Flash("Danışman silindi. İlanları danışmansız olarak kaldı.");
        return RedirectToAction(nameof(Index));
    }
}

public class PostsController : AdminControllerBase
{
    private readonly IPostService _posts;
    public PostsController(IPostService posts) => _posts = posts;

    public async Task<IActionResult> Index(CancellationToken ct) => View(await _posts.GetAllAsync(ct));

    public IActionResult Create() => View("Edit", new Post());

    public async Task<IActionResult> Edit(int id, CancellationToken ct) =>
        await _posts.GetByIdAsync(id, ct) is { } p ? View(p) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Save(Post model, CancellationToken ct)
    {
        ModelState.Remove(nameof(Post.Slug)); // boşsa başlıktan üretilir (ISlugGenerator)
        if (ModelState.IsValid)
        {
            var result = await _posts.SaveAsync(model, ct);
            if (result.Succeeded) { Flash("Yazı kaydedildi."); return RedirectToAction(nameof(Index)); }
            ModelState.AddErrors(result, nameof(Post.Slug));
        }
        return View("Edit", model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if ((await _posts.DeleteAsync(id, ct)).Succeeded) Flash("Yazı silindi.");
        return RedirectToAction(nameof(Index));
    }
}

public class TestimonialsController : AdminControllerBase
{
    private readonly ITestimonialService _testimonials;
    private readonly IAgentService _agents;
    public TestimonialsController(ITestimonialService testimonials, IAgentService agents) { _testimonials = testimonials; _agents = agents; }

    public async Task<IActionResult> Index(CancellationToken ct) => View(await _testimonials.GetAllAsync(ct));

    public async Task<IActionResult> Create(CancellationToken ct) { await Lookups(ct); return View("Edit", new Testimonial { IsApproved = true }); }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var t = await _testimonials.GetByIdAsync(id, ct);
        if (t is null) return NotFound();
        await Lookups(ct);
        return View(t);
    }

    [HttpPost]
    public async Task<IActionResult> Save(Testimonial model, CancellationToken ct)
    {
        ModelState.Remove(nameof(Testimonial.Agent));
        if (ModelState.IsValid)
        {
            var result = await _testimonials.SaveAsync(model, ct);
            if (result.Succeeded) { Flash("Yorum kaydedildi."); return RedirectToAction(nameof(Index)); }
            ModelState.AddErrors(result);
        }
        await Lookups(ct);
        return View("Edit", model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if ((await _testimonials.DeleteAsync(id, ct)).Succeeded) Flash("Yorum silindi.");
        return RedirectToAction(nameof(Index));
    }

    private async Task Lookups(CancellationToken ct) =>
        ViewBag.Agents = new SelectList((await _agents.GetAllAsync(ct)).OrderBy(a => a.FirstName).Select(a => new { a.Id, Name = a.FullName }), "Id", "Name");
}

public class PagesController : AdminControllerBase
{
    private readonly IContentPageService _pages;
    public PagesController(IContentPageService pages) => _pages = pages;

    public async Task<IActionResult> Index(CancellationToken ct) => View(await _pages.GetAllAsync(ct));

    public IActionResult Create() => View("Edit", new ContentPage());

    public async Task<IActionResult> Edit(int id, CancellationToken ct) =>
        await _pages.GetByIdAsync(id, ct) is { } p ? View(p) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Save(ContentPage model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await _pages.SaveAsync(model, ct);
            if (result.Succeeded) { Flash("Sayfa kaydedildi."); return RedirectToAction(nameof(Index)); }
            ModelState.AddErrors(result, nameof(ContentPage.Slug));
        }
        return View("Edit", model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if ((await _pages.DeleteAsync(id, ct)).Succeeded) Flash("Sayfa silindi.");
        return RedirectToAction(nameof(Index));
    }
}

/// <summary>Gelen kutusu: iletişim mesajları, mülk listeleme talepleri, kariyer başvuruları, arama uyarıları.</summary>
public class MessagesController : AdminControllerBase
{
    private readonly IInquiryService _inquiries;
    public MessagesController(IInquiryService inquiries) => _inquiries = inquiries;

    public async Task<IActionResult> Index(string tab = "messages", CancellationToken ct = default)
    {
        var inbox = await _inquiries.GetInboxAsync(200, ct);
        ViewBag.Tab = tab;
        ViewBag.Messages = inbox.Messages;
        ViewBag.Applications = inbox.Applications;
        ViewBag.Alerts = inbox.Alerts;
        return View();
    }

    private static InboxKind Kind(string kind) => kind switch { "app" => InboxKind.Application, "alert" => InboxKind.Alert, _ => InboxKind.Message };
    private static string Tab(InboxKind kind) => kind switch { InboxKind.Application => "applications", InboxKind.Alert => "alerts", _ => "messages" };

    [HttpPost]
    public async Task<IActionResult> MarkRead(int id, string kind, CancellationToken ct)
    {
        var k = Kind(kind);
        await _inquiries.ToggleReadAsync(k, id, ct);
        return RedirectToAction(nameof(Index), new { tab = Tab(k) });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, string kind, CancellationToken ct)
    {
        var k = Kind(kind);
        await _inquiries.DeleteAsync(k, id, ct);
        return RedirectToAction(nameof(Index), new { tab = Tab(k) });
    }
}

public class SettingsController : AdminControllerBase
{
    private readonly ISiteSettingsService _settings;
    public SettingsController(ISiteSettingsService settings) => _settings = settings;

    public async Task<IActionResult> Index(CancellationToken ct) => View(await _settings.GetAllAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Index(Dictionary<string, string?> values, CancellationToken ct)
    {
        await _settings.SaveAsync(values, ct);
        Flash("Ayarlar kaydedildi.");
        return RedirectToAction(nameof(Index));
    }
}
