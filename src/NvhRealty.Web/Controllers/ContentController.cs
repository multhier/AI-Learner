using Microsoft.AspNetCore.Mvc;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Model.Enums;
using NvhRealty.Web.Models.ViewModels;

namespace NvhRealty.Web.Controllers;

/// <summary>Blog ("Helpful Hints"), Haberler, Müşteri Yorumları ve CMS sayfaları.</summary>
public class ContentController : Controller
{
    private const int PageSize = 7;
    private readonly IPostService _posts;
    private readonly ITestimonialService _testimonials;
    private readonly IContentPageService _pages;

    public ContentController(IPostService posts, ITestimonialService testimonials, IContentPageService pages)
    {
        _posts = posts;
        _testimonials = testimonials;
        _pages = pages;
    }

    [HttpGet("blog")]
    public Task<IActionResult> Blog(int page = 1, CancellationToken ct = default) => PostList(PostCategory.Blog, page, ct);

    [HttpGet("news")]
    public Task<IActionResult> News(int page = 1, CancellationToken ct = default) => PostList(PostCategory.News, page, ct);

    private async Task<IActionResult> PostList(PostCategory category, int page, CancellationToken ct) =>
        View("Blog", new BlogIndexViewModel
        {
            Category = category,
            Posts = await _posts.GetPublishedAsync(category, page, PageSize, ct),
            Archive = await _posts.GetArchiveAsync(category, ct)
        });

    [HttpGet("blog/{slug}")]
    [HttpGet("news/{slug}")]
    public async Task<IActionResult> Post(string slug, CancellationToken ct) =>
        await _posts.GetPublishedBySlugAsync(slug, ct) is { } post ? View(post) : NotFound();

    [HttpGet("testimonials")]
    public async Task<IActionResult> Testimonials(CancellationToken ct) => View(await _testimonials.GetApprovedAsync(ct));

    /// <summary>CMS sayfası: /page/about, /page/disclaimer, /page/relocation ...</summary>
    [HttpGet("page/{slug}")]
    public async Task<IActionResult> Page(string slug, CancellationToken ct) =>
        await _pages.GetBySlugAsync(slug, ct) is { } page ? View("Page", new ContentPageViewModel { Page = page }) : NotFound();

    /// <summary>Resources: /resources/buyers, /resources/sellers, /resources/renters</summary>
    [HttpGet("resources/{sub}")]
    public Task<IActionResult> Resources(string sub, CancellationToken ct) => Page(sub, ct);
}
