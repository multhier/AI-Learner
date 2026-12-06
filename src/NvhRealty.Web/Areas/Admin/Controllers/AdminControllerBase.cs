using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NvhRealty.Dal.Identity;

namespace NvhRealty.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
[AutoValidateAntiforgeryToken]
public abstract class AdminControllerBase : Controller
{
    protected void Flash(string message) => TempData["Success"] = message;
}
