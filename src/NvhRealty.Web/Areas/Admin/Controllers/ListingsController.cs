using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Core.Abstractions;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;
using NvhRealty.Web.Infrastructure;

namespace NvhRealty.Web.Areas.Admin.Controllers;

public class ListingsController : AdminControllerBase
{
    private readonly IListingService _listings;
    private readonly IAgentService _agents;
    private readonly IFileStorage _files;

    public ListingsController(IListingService listings, IAgentService agents, IFileStorage files)
    {
        _listings = listings;
        _agents = agents;
        _files = files;
    }

    public async Task<IActionResult> Index(string? q, ListingType? type, ListingStatus? status, int page = 1, CancellationToken ct = default)
    {
        var filter = new AdminListingFilter { Query = q, Type = type, Status = status, Page = Math.Max(1, page) };
        var result = await _listings.GetAdminPageAsync(filter, ct);
        ViewBag.Total = result.TotalCount;
        ViewBag.Page = result.Page;
        ViewBag.PageSize = result.PageSize;
        ViewBag.Q = q; ViewBag.Type = type; ViewBag.Status = status;
        return View(result.Items);
    }

    public async Task<IActionResult> Create(CancellationToken ct)
    {
        await LoadLookupsAsync(ct);
        return View("Edit", new Listing { ListedOn = DateTime.UtcNow });
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var listing = await _listings.GetForEditAsync(id, ct);
        if (listing is null) return NotFound();
        await LoadLookupsAsync(ct);
        return View(listing);
    }

    [HttpPost]
    public async Task<IActionResult> Save(Listing model, string? photoUrls, List<IFormFile>? uploads, CancellationToken ct)
    {
        ModelState.Remove(nameof(Listing.Neighborhood));
        ModelState.Remove(nameof(Listing.Agent));
        ModelState.Remove(nameof(Listing.Photos));

        var urls = (photoUrls ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        try
        {
            foreach (var f in uploads ?? new())
                if (await _files.SaveImageAsync(f, "listings", ct) is string u) urls.Add(u);
        }
        catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }

        if (ModelState.IsValid)
        {
            var result = await _listings.SaveAsync(model, urls, ct);
            if (result.Succeeded)
            {
                Flash("İlan kaydedildi.");
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddErrors(result);
        }

        model.Photos = urls.Select((u, i) => new ListingPhoto { Url = u, SortOrder = i }).ToList();
        await LoadLookupsAsync(ct);
        return View("Edit", model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if ((await _listings.DeleteAsync(id, ct)).Succeeded) Flash("İlan silindi.");
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLookupsAsync(CancellationToken ct)
    {
        var areas = await _listings.GetAreasWithNeighborhoodsAsync(ct);
        // Aynı bölgedeki semtler aynı SelectListGroup nesnesini paylaşmalı (optgroup)
        ViewBag.Neighborhoods = areas.SelectMany(a =>
        {
            var group = new SelectListGroup { Name = a.Name };
            return a.Neighborhoods.Select(n => new SelectListItem(n.Name, n.Id.ToString()) { Group = group });
        }).ToList();
        ViewBag.Agents = new SelectList((await _agents.GetAllAsync(ct)).OrderBy(a => a.FirstName).Select(a => new { a.Id, Name = a.FullName }), "Id", "Name");
    }
}
