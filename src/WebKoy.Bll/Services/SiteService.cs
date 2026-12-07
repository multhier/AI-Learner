using Microsoft.Extensions.Options;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Options;
using WebKoy.Bll.Repositories;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Core.Exceptions;
using WebKoy.Model.Entities;
using WebKoy.Model.Rules;

namespace WebKoy.Bll.Services;

public class SiteService(IAppUnitOfWork uow, ITagService tags, IOptions<PlatformOptions> options) : ISiteService
{
    private const int MaxComments = 100;

    public Task<Site?> GetByOwnerAsync(string ownerId) => uow.Sites.GetByOwnerAsync(ownerId);

    public Task<Site?> GetByNameAsync(string name) => uow.Sites.GetByNameAsync(SiteNameRules.Normalize(name));

    public async Task<Site> GetRequiredByOwnerAsync(string ownerId) =>
        await GetByOwnerAsync(ownerId) ?? throw new NotFoundException("Siteniz bulunamadı.");

    public string SiteUrl(string siteName, string? path = null) => options.Value.SiteUrl(siteName, path);

    public async Task<SiteSettingsDto> GetSettingsAsync(string ownerId)
    {
        var site = await GetRequiredByOwnerAsync(ownerId);
        var tagNames = await uow.SiteTags.GetTagNamesAsync(site.Id);
        return new SiteSettingsDto(site.Name, site.Title, site.Description, string.Join(", ", tagNames), site.ApiKeyCreatedAt);
    }

    public async Task UpdateSettingsAsync(string ownerId, string? title, string? description, string? tagInput)
    {
        var site = await GetRequiredByOwnerAsync(ownerId);
        site.Title = Clean(title, 100);
        site.Description = Clean(description, 500);
        await tags.ReplaceTagsAsync(site, tagInput);
        await uow.SaveChangesAsync();
    }

    public async Task<SiteProfileDto?> GetProfileAsync(string name, string? viewerId, bool viewerIsAdmin)
    {
        var site = await GetByNameAsync(name);
        if (site is null || (site.IsBanned && !viewerIsAdmin)) return null;

        var comments = await uow.Comments.GetForSiteAsync(site.Id, MaxComments);
        foreach (var c in comments)
            c.CanDelete = viewerIsAdmin || (viewerId is not null && (c.AuthorId == viewerId || site.OwnerId == viewerId));

        return new SiteProfileDto(
            site,
            SiteUrl(site.Name),
            await uow.Follows.CountForSiteAsync(site.Id),
            await uow.Likes.CountForSiteAsync(site.Id),
            viewerId is not null && await uow.Follows.ExistsAsync(viewerId, site.Id),
            viewerId is not null && await uow.Likes.ExistsAsync(viewerId, site.Id),
            viewerId == site.OwnerId,
            await uow.SiteTags.GetTagNamesAsync(site.Id),
            comments);
    }

    public async Task<SiteInfoDto?> GetInfoAsync(Site site) =>
        new(site.Name, site.Views, site.Hits, site.CreatedAt,
            site.UpdatedAt > site.CreatedAt ? site.UpdatedAt : null,
            await uow.SiteTags.GetTagNamesAsync(site.Id));

    private static string? Clean(string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var v = value.Trim();
        if (v.Length > max) throw new BusinessException($"En fazla {max} karakter girebilirsiniz.");
        return v;
    }
}
