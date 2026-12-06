using Microsoft.AspNetCore.Mvc;
using Sozluk.Core.Results;
using Sozluk.Web.Extensions;

namespace Sozluk.Web.Controllers;

/// <summary>Controller'ların ortak yardımcıları: oturumdaki yazar ve servis sonucunun HTTP karşılığı.</summary>
public abstract class SozlukControllerBase : Controller
{
    protected int? AuthorId => User.AuthorId();

    /// <summary>[Authorize] olan action'larda kullanılır.</summary>
    protected int CurrentAuthorId => User.AuthorId() ?? throw new InvalidOperationException("oturum yok");

    protected bool IsAjax => Request.Headers.XRequestedWith == "XMLHttpRequest";

    protected IActionResult Failure(Result result) => result.Error switch
    {
        ResultError.NotFound => IsAjax ? NotFound(new { error = result.Message }) : View("NotFound", result.Message),
        ResultError.Forbidden => IsAjax ? StatusCode(403, new { error = result.Message }) : View("Forbidden", result.Message),
        _ => BadRequest(new { error = result.Message })
    };

    protected IActionResult BackWithError(string url, Result result)
    {
        TempData["Error"] = result.Message;
        return LocalRedirect(url);
    }

    protected static string TopicUrl(string slug, int id) => $"/baslik/{slug}--{id}";
}
