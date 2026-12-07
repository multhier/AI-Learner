using Microsoft.EntityFrameworkCore;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Repositories;
using WebKoy.Dal.Context;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Repositories;

public class CommentRepository(AppDbContext db) : EfRepository<Comment>(db), ICommentRepository
{
    public async Task<IReadOnlyList<CommentDto>> GetForSiteAsync(int siteId, int take) =>
        await Set.AsNoTracking().Where(c => c.SiteId == siteId)
            .OrderByDescending(c => c.CreatedAt).Take(take)
            .Select(c => new CommentDto
            {
                Id = c.Id,
                AuthorId = c.AuthorId,
                Body = c.Body,
                CreatedAt = c.CreatedAt,
                AuthorSite = c.Author.Site != null ? c.Author.Site.Name : c.Author.UserName!,
            }).ToListAsync();

    public Task<Comment?> GetWithSiteAsync(int id) => Set.Include(c => c.Site).FirstOrDefaultAsync(c => c.Id == id);
    public Task<List<Comment>> GetByAuthorAsync(string authorId) => Set.Where(c => c.AuthorId == authorId).ToListAsync();
}
