using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Dtos;
using Sozluk.Web.Models;

namespace Sozluk.Web.Controllers;

public class AccountController(IAuthService auth) : SozlukControllerBase
{
    [HttpGet("/giris")]
    public IActionResult Login(string? returnUrl) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost("/giris")]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await auth.LoginAsync(new LoginRequest(model.NickOrEmail, model.Password), ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", result.Message!);
            return View(model);
        }
        return LocalRedirect(Url.IsLocalUrl(model.ReturnUrl) ? model.ReturnUrl! : "/");
    }

    [HttpGet("/kayit")]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost("/kayit")]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await auth.RegisterAsync(new RegisterRequest(model.Nick, model.Email, model.Password), ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", result.Message!);
            return View(model);
        }
        TempData["Info"] = "hoş geldin çaylak. entry'lerin moderasyon onayıyla yazarlığa terfi edeceksin.";
        return Redirect("/");
    }

    [Authorize, HttpPost("/cikis")]
    public async Task<IActionResult> Logout()
    {
        await auth.LogoutAsync();
        return Redirect("/");
    }
}
