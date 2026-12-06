using Microsoft.AspNetCore.Mvc;

namespace NvhRealty.Web.Areas.Admin.Controllers;

/// <summary>"Canlı Destek": ziyaretçi sohbetlerini gerçek zamanlı yanıtlama ekranı (veri SignalR ile gelir).</summary>
public class ChatController : AdminControllerBase
{
    [HttpGet("/admin/chat")]
    public IActionResult Index() => View();
}
