using Microsoft.AspNetCore.Mvc;
using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Web.Models.ViewModels;

namespace NvhRealty.Web.Controllers;

/// <summary>Danışmanlar: alfabetik gezinme, dil ve isim filtresi, profil sayfası.</summary>
[Route("agents")]
public class AgentsController : Controller
{
    private readonly IAgentService _agents;
    private readonly IVCardBuilder _vcard;

    public AgentsController(IAgentService agents, IVCardBuilder vcard)
    {
        _agents = agents;
        _vcard = vcard;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? letter, string? language, string? name, CancellationToken ct)
    {
        var dir = await _agents.GetDirectoryAsync(new AgentDirectoryQuery(letter, language, name), ct);
        return View(new AgentIndexViewModel
        {
            Management = dir.Management,
            Agents = dir.Agents,
            Languages = dir.Languages,
            Letter = letter,
            Language = language,
            Name = name
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var profile = await _agents.GetProfileAsync(id, ct);
        if (profile is null) return NotFound();
        return View(new AgentDetailsViewModel
        {
            Agent = profile.Agent,
            Listings = profile.Listings,
            Testimonials = profile.Testimonials,
            Contact = new ContactFormModel { AgentId = id, ReturnUrl = Url.Action(nameof(Details), new { id }) }
        });
    }

    /// <summary>"Click to Add V-Card"</summary>
    [HttpGet("{id:int}/vcard")]
    public async Task<IActionResult> VCard(int id, CancellationToken ct)
    {
        var profile = await _agents.GetProfileAsync(id, ct);
        if (profile is null) return NotFound();
        var a = profile.Agent;
        return File(System.Text.Encoding.UTF8.GetBytes(_vcard.Build(a)), "text/vcard", $"{a.FirstName}-{a.LastName}.vcf");
    }
}
