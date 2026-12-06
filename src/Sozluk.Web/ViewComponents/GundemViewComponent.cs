using Microsoft.AspNetCore.Mvc;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Enums;

namespace Sozluk.Web.ViewComponents;

/// <summary>Sol çerçeve: gündem / bugün / dün.</summary>
public class GundemViewComponent(IGundemService gundem) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var mode = HttpContext.Request.Query["sol"].ToString() switch
        {
            "bugun" => GundemMode.Bugun,
            "dun" => GundemMode.Dun,
            _ => GundemMode.Gundem
        };
        ViewBag.Mode = mode;
        return View(await gundem.GetAsync(mode, HttpContext.RequestAborted));
    }
}
