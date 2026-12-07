using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using WebKoy.Bll.Common;
using WebKoy.Core.Exceptions;

namespace WebKoy.Web.Controllers;

/// <summary>Panel controller'larının ortak yardımcıları. İş mantığı içermez; Bll servislerini çağırır.</summary>
public abstract class AppController : Controller
{
    protected string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
    protected string RequiredUserId => UserId ?? throw new UnauthorizedAccessException();
    protected bool IsAdmin => User.IsInRole(Roles.Admin);

    protected void Flash(string message, bool error = false) =>
        TempData[error ? "Error" : "Success"] = message;

    /// <summary>İş kuralı hatalarını (BusinessException) kullanıcıya flash mesajı olarak gösterir.</summary>
    protected async Task<bool> TryRun(Func<Task> action)
    {
        try
        {
            await action();
            return true;
        }
        catch (NotFoundException) { throw; }
        catch (BusinessException ex)
        {
            Flash(ex.Message, error: true);
            return false;
        }
    }
}
