using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using WebKoy.Bll.Common;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Options;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Core.Exceptions;
using WebKoy.Model.Rules;
using WebKoy.Web.Hubs;
using WebKoy.Web.Models.ViewModels;

namespace WebKoy.Web.Controllers;

[Authorize, Route("dashboard/[action]"), EnableRateLimiting("write")]
public class DashboardController(
    ISiteService sites,
    ISiteFileService files,
    IApiKeyService apiKeys,
    IHubContext<EditorHub> editorHub,
    IOptions<PlatformOptions> options) : AppController
{
    private readonly PlatformOptions _opt = options.Value;

    [HttpGet("/dashboard")]
    public async Task<IActionResult> Index(string? dir = "")
    {
        var site = await sites.GetRequiredByOwnerAsync(RequiredUserId);
        var path = SitePath.Normalize(dir) ?? "";
        if (path.Length > 0 && await files.FindAsync(site.Id, path) is not { IsDirectory: true })
            return RedirectToAction(nameof(Index));

        return View(new DashboardViewModel
        {
            Site = site,
            Dir = path,
            Items = await files.ListAsync(site.Id, path),
            QuotaBytes = _opt.QuotaBytes,
            MaxFileBytes = _opt.MaxFileBytes,
            SiteUrl = _opt.SiteUrl(site.Name),
        });
    }

    [HttpPost]
    [RequestSizeLimit(1024L * 1024 * 1024)]
    public async Task<IActionResult> Upload(string? dir)
    {
        var site = await sites.GetRequiredByOwnerAsync(RequiredUserId);
        var uploads = Request.Form.Files;
        await TryRun(async () =>
        {
            var items = uploads.Select(f => new UploadItem(f.FileName, f.Length, f.OpenReadStream)).ToList();
            var r = await files.UploadAsync(site, dir ?? "", items, HttpContext.RequestAborted);
            Flash(r.Unchanged == 0 ? $"{r.Written} dosya yüklendi." : $"{r.Written} dosya yüklendi, {r.Unchanged} dosya zaten günceldi.");
            await NotifySiteChangedAsync(site.Id, null);
        });
        return RedirectToAction(nameof(Index), new { dir });
    }

    [HttpPost]
    public async Task<IActionResult> NewFolder(string? dir, string name)
    {
        var site = await sites.GetRequiredByOwnerAsync(RequiredUserId);
        if (await TryRun(() => files.CreateFolderAsync(site, SitePath.Combine(dir ?? "", name ?? ""))))
            Flash("Klasör oluşturuldu.");
        return RedirectToAction(nameof(Index), new { dir });
    }

    [HttpPost]
    public async Task<IActionResult> NewFile(string? dir, string name)
    {
        var site = await sites.GetRequiredByOwnerAsync(RequiredUserId);
        var path = SitePath.Combine(dir ?? "", name ?? "");
        var ok = await TryRun(() => files.SaveTextAsync(site, path, "", mustBeNew: true));
        return ok ? RedirectToAction(nameof(Edit), new { path = SitePath.Normalize(path) }) : RedirectToAction(nameof(Index), new { dir });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string path)
    {
        var site = await sites.GetRequiredByOwnerAsync(RequiredUserId);
        if (await TryRun(() => files.DeleteAsync(site, path)))
        {
            Flash($"'{SitePath.FileName(path)}' silindi.");
            await NotifySiteChangedAsync(site.Id, SitePath.Normalize(path));
        }
        return RedirectToAction(nameof(Index), new { dir = SitePath.Parent(SitePath.Normalize(path) ?? "") });
    }

    [HttpPost]
    public async Task<IActionResult> Rename(string path, string newPath)
    {
        var site = await sites.GetRequiredByOwnerAsync(RequiredUserId);
        if (await TryRun(() => files.RenameAsync(site, path, newPath)))
        {
            Flash("Yeniden adlandırıldı.");
            await NotifySiteChangedAsync(site.Id, SitePath.Normalize(path));
        }
        return RedirectToAction(nameof(Index), new { dir = SitePath.Parent(SitePath.Normalize(path) ?? "") });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string path)
    {
        var site = await sites.GetRequiredByOwnerAsync(RequiredUserId);
        try
        {
            var file = await files.ReadTextAsync(site.Id, path);
            return View(new EditFileViewModel
            {
                Path = file.Path,
                Content = file.Content,
                Sha1 = file.Sha1,
                SiteUrl = _opt.SiteUrl(site.Name, file.Path),
                Language = SitePath.Extension(file.Path),
            });
        }
        catch (BusinessException ex) when (ex is not NotFoundException)
        {
            Flash(ex.Message, error: true);
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>SignalR bağlantısı yoksa düzenleyicinin kullandığı yedek kaydetme ucu (JSON döner).</summary>
    [HttpPost]
    public async Task<IActionResult> Save(string path, string? content, string? baseSha1)
    {
        var site = await sites.GetRequiredByOwnerAsync(RequiredUserId);
        try
        {
            var r = await files.SaveTextAsync(site, path, content ?? "", expectedSha1: string.IsNullOrEmpty(baseSha1) ? null : baseSha1);
            if (r.Changed) await editorHub.Clients.Group(EditorHub.SiteGroup(site.Id)).SendAsync("FileSaved", r.Path, r.Sha1, (string?)null);
            return Json(new { ok = true, sha1 = r.Sha1, storage = Format.Bytes(r.SiteStorageBytes) });
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { ok = false, error = ex.Message, conflict = ex.ErrorType == "conflict" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Settings()
    {
        var s = await sites.GetSettingsAsync(RequiredUserId);
        return View(new SiteSettingsViewModel
        {
            Name = s.Name,
            Title = s.Title,
            Description = s.Description,
            Tags = s.Tags,
            ApiKeyCreatedAt = s.ApiKeyCreatedAt,
            NewApiKey = TempData["NewApiKey"] as string,
            ApiBaseUrl = ApiBaseUrl,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Settings(SiteSettingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var s = await sites.GetSettingsAsync(RequiredUserId);
            model.Name = s.Name;
            model.ApiKeyCreatedAt = s.ApiKeyCreatedAt;
            model.ApiBaseUrl = ApiBaseUrl;
            return View(model);
        }
        if (await TryRun(() => sites.UpdateSettingsAsync(RequiredUserId, model.Title, model.Description, model.Tags)))
            Flash("Ayarlar kaydedildi.");
        return RedirectToAction(nameof(Settings));
    }

    [HttpPost]
    public async Task<IActionResult> ApiKey(bool revoke = false)
    {
        if (revoke)
        {
            await apiKeys.RevokeAsync(RequiredUserId);
            Flash("API anahtarı iptal edildi.");
        }
        else
        {
            TempData["NewApiKey"] = await apiKeys.RegenerateAsync(RequiredUserId);
            Flash("Yeni API anahtarı oluşturuldu. Eski anahtar artık çalışmaz.");
        }
        return RedirectToAction(nameof(Settings));
    }

    private string ApiBaseUrl => $"{Request.Scheme}://{Request.Host}/api";

    private Task NotifySiteChangedAsync(int siteId, string? path) =>
        editorHub.Clients.Group(EditorHub.SiteGroup(siteId)).SendAsync("FileSaved", path, (string?)null, (string?)null);
}
