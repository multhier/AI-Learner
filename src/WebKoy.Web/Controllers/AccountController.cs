using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using WebKoy.Bll.Abstractions;
using WebKoy.Bll.Common;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Options;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Model.Entities;
using WebKoy.Web.Models.ViewModels;

namespace WebKoy.Web.Controllers;

/// <summary>
/// Oturum işlemleri. Kayıt/silme iş akışı <see cref="IAccountService"/>'tedir; burada yalnızca
/// HTTP'ye özgü işler (çerezle oturum açma, e-posta bağlantısı üretme) yapılır.
/// </summary>
[Route("account/[action]")]
public class AccountController(
    UserManager<AppUser> users,
    SignInManager<AppUser> signIn,
    IAccountService accounts,
    IEmailSender emailSender,
    ICaptchaVerifier captcha,
    IOptions<PlatformOptions> options) : AppController
{
    private readonly PlatformOptions _opt = options.Value;

    [HttpGet]
    public IActionResult Register() => User.Identity?.IsAuthenticated == true ? RedirectToAction("Index", "Dashboard") : View(new RegisterViewModel());

    [HttpPost, EnableRateLimiting("auth")]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (await accounts.ValidateSiteNameAsync(model.SiteName) is { } nameError)
            ModelState.AddModelError(nameof(model.SiteName), nameError);

        if (ModelState.IsValid && !await captcha.VerifyAsync(Request.Form["h-captcha-response"], HttpContext.Connection.RemoteIpAddress?.ToString()))
            ModelState.AddModelError("", "Lütfen robot olmadığınızı doğrulayın.");

        if (!ModelState.IsValid) return View(model);

        var result = await accounts.RegisterAsync(new RegisterRequest(model.SiteName, model.Email, model.Password, model.Tags));
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError("", e);
            return View(model);
        }

        var user = result.User!;
        await SendConfirmationAsync(user);
        if (_opt.RequireConfirmedEmail)
        {
            Flash("Hesabınız oluşturuldu. Giriş yapmadan önce e-postanıza gelen bağlantıyla adresinizi doğrulayın.");
            return RedirectToAction(nameof(Login));
        }

        await signIn.SignInAsync(user, isPersistent: false);
        Flash($"Siteniz hazır: {_opt.SiteUrl(user.UserName!)}");
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var login = model.Login.Trim();
        var user = login.Contains('@') ? await users.FindByEmailAsync(login) : await users.FindByNameAsync(login.ToLowerInvariant());
        if (user is null)
        {
            ModelState.AddModelError("", "Giriş bilgileri hatalı.");
            return View(model);
        }

        var result = await signIn.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
            return Url.IsLocalUrl(model.ReturnUrl) ? Redirect(model.ReturnUrl!) : RedirectToAction("Index", "Dashboard");

        ModelState.AddModelError("", result switch
        {
            { IsLockedOut: true } => "Çok fazla hatalı deneme. Lütfen 15 dakika sonra tekrar deneyin.",
            { IsNotAllowed: true } => "E-posta adresinizi doğrulamanız gerekiyor.",
            _ => "Giriş bilgileri hatalı.",
        });
        return View(model);
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> ConfirmEmail(string userId, string code)
    {
        var user = await users.FindByIdAsync(userId);
        if (user is null) return NotFound();
        IdentityResult? result = null;
        try { result = await users.ConfirmEmailAsync(user, Decode(code)); } catch (FormatException) { }
        var ok = result?.Succeeded == true;
        Flash(ok ? "E-posta adresiniz doğrulandı, giriş yapabilirsiniz." : "Doğrulama bağlantısı geçersiz veya süresi dolmuş.", !ok);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult ForgotPassword() => View();

    [HttpPost, EnableRateLimiting("auth")]
    public async Task<IActionResult> ForgotPassword(string email)
    {
        var user = string.IsNullOrWhiteSpace(email) ? null : await users.FindByEmailAsync(email.Trim());
        if (user is not null)
        {
            var token = await users.GeneratePasswordResetTokenAsync(user);
            var link = Url.Action(nameof(ResetPassword), "Account", new { userId = user.Id, code = Encode(token) }, Request.Scheme)!;
            await emailSender.SendEmailAsync(user.Email!, "Şifre sıfırlama",
                $"Şifrenizi sıfırlamak için <a href=\"{HtmlEncoder.Default.Encode(link)}\">buraya tıklayın</a>. Bu isteği siz yapmadıysanız bu e-postayı yok sayın.");
        }
        // Hesap var mı yok mu, sızdırmamak için her durumda aynı mesaj.
        Flash("Bu adrese kayıtlı bir hesap varsa şifre sıfırlama bağlantısı gönderildi.");
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult ResetPassword(string userId, string code) => View(new ResetPasswordViewModel { UserId = userId, Code = code });

    [HttpPost, EnableRateLimiting("auth")]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await users.FindByIdAsync(model.UserId);
        IdentityResult? result = null;
        if (user is not null)
        {
            try { result = await users.ResetPasswordAsync(user, Decode(model.Code), model.Password); }
            catch (FormatException) { }
        }
        if (result?.Succeeded != true)
        {
            foreach (var e in result?.Errors ?? [])
                if (e.Code != "InvalidToken") ModelState.AddModelError("", IdentityErrorTranslator.Translate(e));
            if (ModelState.ErrorCount == 0) ModelState.AddModelError("", "Bağlantı geçersiz veya süresi dolmuş. Yeniden sıfırlama isteyin.");
            return View(model);
        }
        await users.ResetAccessFailedCountAsync(user!);
        Flash("Şifreniz değiştirildi, giriş yapabilirsiniz.");
        return RedirectToAction(nameof(Login));
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Delete(string confirmName)
    {
        var userId = RequiredUserId;
        if (!await TryRun(() => accounts.DeleteAccountAsync(userId, confirmName)))
            return RedirectToAction("Settings", "Dashboard");

        await signIn.SignOutAsync();
        Flash("Hesabınız ve siteniz kalıcı olarak silindi.");
        return RedirectToAction("Index", "Home");
    }

    private async Task SendConfirmationAsync(AppUser user)
    {
        var token = await users.GenerateEmailConfirmationTokenAsync(user);
        var link = Url.Action(nameof(ConfirmEmail), "Account", new { userId = user.Id, code = Encode(token) }, Request.Scheme)!;
        await emailSender.SendEmailAsync(user.Email!, "E-posta adresinizi doğrulayın",
            $"Merhaba {HtmlEncoder.Default.Encode(user.UserName!)},<br>Hesabınızı doğrulamak için <a href=\"{HtmlEncoder.Default.Encode(link)}\">buraya tıklayın</a>.");
    }

    private static string Encode(string token) => WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
    private static string Decode(string code) => Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
}
