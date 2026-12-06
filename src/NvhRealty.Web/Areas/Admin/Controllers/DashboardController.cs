using Microsoft.AspNetCore.Mvc;
using NvhRealty.Bll.Services.Interfaces;

namespace NvhRealty.Web.Areas.Admin.Controllers;

public class DashboardController : AdminControllerBase
{
    private readonly IDashboardService _dashboard;
    public DashboardController(IDashboardService dashboard) => _dashboard = dashboard;

    [HttpGet("/admin")]
    public async Task<IActionResult> Index(CancellationToken ct) => View(await _dashboard.GetStatsAsync(ct));
}
