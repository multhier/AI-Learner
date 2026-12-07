using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Options;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Model.Entities;
using WebKoy.Model.Rules;
using WebKoy.Web.Infrastructure;

namespace WebKoy.Web.Middleware;

/// <summary>
/// "{site}.{SitesDomain}" adresine gelen istekleri yakalar ve kullanıcı dosyalarını sunar.
/// Panel uygulamasının geri kalanı bu alan adında hiç çalışmaz; böylece kullanıcı JavaScript'i
/// panelin çerezlerine/oturumuna erişemez. Veri erişimi <see cref="ISiteHostingService"/> üzerindendir.
/// </summary>
public class UserSiteMiddleware(RequestDelegate next, IOptions<PlatformOptions> options)
{
    private readonly PlatformOptions _opt = options.Value;

    public async Task InvokeAsync(HttpContext ctx, ISiteHostingService hosting)
    {
        var host = ctx.Request.Host.Host.ToLowerInvariant();
        var suffix = "." + _opt.SitesDomain.ToLowerInvariant();
        if (!host.EndsWith(suffix, StringComparison.Ordinal))
        {
            await next(ctx);
            return;
        }

        ctx.Response.Headers[HeaderNames.XContentTypeOptions] = "nosniff";
        ctx.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

        if (!HttpMethods.IsGet(ctx.Request.Method) && !HttpMethods.IsHead(ctx.Request.Method))
        {
            ctx.Response.StatusCode = StatusCodes.Status405MethodNotAllowed;
            return;
        }

        var site = await hosting.FindSiteAsync(host[..^suffix.Length]);
        if (site is null)
        {
            await PlainAsync(ctx, 404, "Böyle bir site yok.");
            return;
        }
        if (site.IsBanned)
        {
            await PlainAsync(ctx, 451, "Bu site kullanım koşullarını ihlal ettiği için askıya alındı.");
            return;
        }

        var requestPath = SitePath.Normalize(Uri.UnescapeDataString(ctx.Request.Path.Value ?? "/"));
        var file = requestPath is null ? null : await hosting.ResolveFileAsync(site.Id, requestPath);
        if (file is null)
        {
            await ServeNotFoundAsync(ctx, hosting, site);
            return;
        }

        // "/blog" -> "blog/index.html" ise göreli bağlantılar bozulmasın diye "/blog/" adresine yönlendir.
        if (requestPath!.Length > 0 && file.Path == requestPath + "/index.html" && !(ctx.Request.Path.Value ?? "").EndsWith('/'))
        {
            ctx.Response.Redirect(ctx.Request.PathBase + ctx.Request.Path + "/" + ctx.Request.QueryString, permanent: true);
            return;
        }

        if (!await ServeFileAsync(ctx, hosting, site, file, 200))
        {
            await ServeNotFoundAsync(ctx, hosting, site);
            return;
        }
        hosting.RecordHit(site.Id);
        if (SitePath.Extension(file.Path) is "html" or "htm")
            await hosting.RecordViewAsync(site.Id, ctx.Connection.RemoteIpAddress?.ToString());
    }

    private static async Task ServeNotFoundAsync(HttpContext ctx, ISiteHostingService hosting, SiteLookup site)
    {
        var nf = await hosting.FindNotFoundPageAsync(site.Id);
        if (nf is null || !await ServeFileAsync(ctx, hosting, site, nf, 404, allowConditional: false))
            await PlainAsync(ctx, 404, "Sayfa bulunamadı.");
    }

    private static async Task<bool> ServeFileAsync(HttpContext ctx, ISiteHostingService hosting, SiteLookup site, SiteFile file, int status, bool allowConditional = true)
    {
        var stream = hosting.OpenRead(site.Id, file.Path);
        if (stream is null) return false;
        await using var _ = stream;

        var etag = new EntityTagHeaderValue($"\"{file.Size:x}-{file.UpdatedAt.Ticks:x}\"");
        var headers = ctx.Response.GetTypedHeaders();
        headers.ETag = etag;
        headers.LastModified = new DateTimeOffset(DateTime.SpecifyKind(file.UpdatedAt, DateTimeKind.Utc));
        headers.CacheControl = new CacheControlHeaderValue { Public = true, MaxAge = TimeSpan.FromMinutes(1) };

        if (allowConditional && ctx.Request.GetTypedHeaders().IfNoneMatch.Any(t => t.Compare(etag, useStrongComparison: false)))
        {
            ctx.Response.StatusCode = StatusCodes.Status304NotModified;
            return true;
        }

        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = ContentTypes.For(file.Path);
        ctx.Response.ContentLength = stream.Length;
        if (!HttpMethods.IsHead(ctx.Request.Method))
            await stream.CopyToAsync(ctx.Response.Body, ctx.RequestAborted);
        return true;
    }

    private static async Task PlainAsync(HttpContext ctx, int status, string message)
    {
        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "text/plain; charset=utf-8";
        await ctx.Response.WriteAsync(message);
    }
}
