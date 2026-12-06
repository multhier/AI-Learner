using System.Security.Cryptography;

namespace NvhRealty.Web.Infrastructure;

/// <summary>
/// Her ziyaretçiye tahmin edilemez, HttpOnly bir sohbet anahtarı verir.
/// SignalR hub'ı ziyaretçinin hangi sohbetin sahibi olduğunu bu çerezden anlar,
/// böylece kimse başkasının sohbetini okuyamaz ya da mesajını düzenleyemez.
/// </summary>
public sealed class ChatVisitorCookieMiddleware
{
    public const string CookieName = "chat_visitor";
    private readonly RequestDelegate _next;
    public ChatVisitorCookieMiddleware(RequestDelegate next) => _next = next;

    public Task InvokeAsync(HttpContext context)
    {
        if (HttpMethods.IsGet(context.Request.Method) && !context.Request.Cookies.ContainsKey(CookieName)
            && !context.Request.Path.StartsWithSegments("/hubs"))
        {
            var key = Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLowerInvariant();
            context.Response.Cookies.Append(CookieName, key, new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Secure = context.Request.IsHttps,
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            });
        }
        return _next(context);
    }

    public static string? GetKey(HttpContext? context) =>
        context?.Request.Cookies.TryGetValue(CookieName, out var key) == true && key.Length is >= 32 and <= 64 ? key : null;
}
