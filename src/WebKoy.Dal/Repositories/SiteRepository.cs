using Microsoft.EntityFrameworkCore;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Repositories;
using WebKoy.Core.Paging;
using WebKoy.Dal.Context;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Repositories;

public class SiteRepository(AppDbContext db) : EfRepository<Site>(db), ISiteRepository
{
    public Task<Site?> GetByNameAsync(string name) => Set.FirstOrDefaultAsync(s => s.Name == name);
    public Task<Site?> GetByOwnerAsync(string ownerId) => Set.FirstOrDefaultAsync(s => s.OwnerId == ownerId);
    public Task<Site?> GetByApiKeyHashAsync(string apiKeyHash) => Set.FirstOrDefaultAsync(s => s.ApiKeyHash == apiKeyHash);
    public Task<bool> NameExistsAsync(string name) => Set.AnyAsync(s => s.Name == name);

    public Task<SiteLookup?> GetLookupAsync(string name) =>
        Set.AsNoTracking().Where(s => s.Name == name).Select(s => new SiteLookup(s.Id, s.Name, s.IsBanned)).FirstOrDefaultAsync();

    public Task<int> CountAsync(bool includeBanned) => includeBanned ? Set.CountAsync() : Set.CountAsync(s => !s.IsBanned);
    public Task<int> CountBannedAsync() => Set.CountAsync(s => s.IsBanned);

    public async Task<IReadOnlyList<SiteCardDto>> GetRecentlyUpdatedAsync(int take) =>
        // Başlangıç dosyalarından sonra gerçekten güncellenmiş siteler.
        await ToCards(Set.Where(s => !s.IsBanned && s.UpdatedAt > s.CreatedAt.AddMinutes(1)).OrderByDescending(s => s.UpdatedAt))
            .Take(take).ToListAsync();

    public async Task<PagedResult<SiteCardDto>> BrowseAsync(BrowseQuery q)
    {
        var query = Set.Where(s => !s.IsBanned);
        if (q.Tag is not null) query = query.Where(s => s.Tags.Any(t => t.Tag.Name == q.Tag));
        if (q.Search is not null)
            query = query.Where(s => s.Name.Contains(q.Search) || (s.Title != null && s.Title.Contains(q.Search)) || (s.Description != null && s.Description.Contains(q.Search)));

        query = q.Sort switch
        {
            "views" => query.OrderByDescending(s => s.Views),
            "most_followed" => query.OrderByDescending(s => s.Followers.Count).ThenByDescending(s => s.Views),
            "likes" => query.OrderByDescending(s => s.Likes.Count).ThenByDescending(s => s.Views),
            "newest" => query.OrderByDescending(s => s.CreatedAt),
            "oldest" => query.OrderBy(s => s.CreatedAt),
            "random" => query.OrderBy(s => Guid.NewGuid()), // SQL Server: NEWID()
            _ => query.OrderByDescending(s => s.UpdatedAt),
        };

        var total = await query.CountAsync();
        var items = await ToCards(query).Skip((q.Page - 1) * q.PageSize).Take(q.PageSize).ToListAsync();
        return new PagedResult<SiteCardDto>(items, q.Page, q.PageSize, total);
    }

    public Task IncrementViewsAsync(int siteId) =>
        Set.Where(s => s.Id == siteId).ExecuteUpdateAsync(s => s.SetProperty(x => x.Views, x => x.Views + 1));

    public Task IncrementHitsAsync(int siteId, long count) =>
        Set.Where(s => s.Id == siteId).ExecuteUpdateAsync(s => s.SetProperty(x => x.Hits, x => x.Hits + count));

    private static IQueryable<SiteCardDto> ToCards(IQueryable<Site> q) => q.Select(s => new SiteCardDto
    {
        Name = s.Name,
        Title = s.Title,
        Description = s.Description,
        Views = s.Views,
        Hits = s.Hits,
        Followers = s.Followers.Count,
        Likes = s.Likes.Count,
        UpdatedAt = s.UpdatedAt,
        Tags = s.Tags.Select(t => t.Tag.Name).ToList(),
    });
}
