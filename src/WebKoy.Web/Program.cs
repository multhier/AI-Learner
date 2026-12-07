using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using WebKoy.Bll;
using WebKoy.Bll.Options;
using WebKoy.Bll.Services;
using WebKoy.Dal;
using WebKoy.Web.Hubs;
using WebKoy.Web.Infrastructure;
using WebKoy.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);
var platform = builder.Configuration.GetSection(PlatformOptions.Section).Get<PlatformOptions>() ?? new PlatformOptions();

// ── Katmanlar ────────────────────────────────────────────────────────────────
// Web yalnızca Bll arayüzlerini kullanır; Dal'a sadece DI kaydı ve Identity için dokunur.
builder.Services.AddDal(builder.Configuration);   // EF Core + SQL Server, Identity, Unit of Work, altyapı
builder.Services.AddBll();                        // İş servisleri (arayüz → uygulama)

// ── Sunum katmanı ────────────────────────────────────────────────────────────
builder.Services.ConfigureApplicationCookie(o =>
{
    o.Cookie.Name = "webkoy.auth";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    // Domain bilinçli olarak AYARLANMADI: çerez yalnızca panel alan adına gider, kullanıcı sitelerine asla.
    o.LoginPath = "/account/login";
    o.LogoutPath = "/account/logout";
    o.AccessDeniedPath = "/account/login";
    o.ExpireTimeSpan = TimeSpan.FromDays(14);
    o.SlidingExpiration = true;
});

builder.Services.AddSignalR(o => o.MaximumReceiveMessageSize = platform.MaxEditableTextBytes + 64 * 1024);

// İstek gövdesi: dosya içeriği + multipart başlıkları için küçük bir pay.
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = platform.MaxRequestBytes + 10 * 1024 * 1024);
builder.WebHost.ConfigureKestrel(k => k.Limits.MaxRequestBodySize = platform.MaxRequestBytes + 10 * 1024 * 1024);

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("auth", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
    // API: anahtar başına dakikada 60 istek.
    o.AddPolicy("api", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Request.Headers.Authorization.ToString() is { Length: > 0 } auth
            ? "key:" + ApiKeyService.Hash(auth)
            : "ip:" + (ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown"),
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 60, Window = TimeSpan.FromMinutes(1) }));
    o.AddPolicy("write", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.User.Identity?.Name ?? ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1) }));
});

builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
    // Üretimde yalnızca kendi ters vekil sunucunuzun IP'sini ekleyin.
    o.KnownNetworks.Clear();
    o.KnownProxies.Clear();
});

builder.Services.AddControllersWithViews(o =>
{
    o.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
    o.Filters.Add<NotFoundExceptionFilter>();
});

var app = builder.Build();

// Veritabanı yoksa oluştur + migration'ları uygula + yönetici hesabını ekle (Visual Studio'da F5 yeterli).
await app.Services.InitializeDatabaseAsync();

app.UseForwardedHeaders();

// Kullanıcı siteleri: panel pipeline'ından ÖNCE, kendi alan adında sunulur.
app.UseMiddleware<UserSiteMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
    ctx.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});

app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapHub<ChatHub>("/hubs/chat");
app.MapHub<EditorHub>("/hubs/editor");
app.MapControllerRoute("site-profile", "site/{name}", new { controller = "Sites", action = "Profile" });
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

app.Run();

public partial class Program;
