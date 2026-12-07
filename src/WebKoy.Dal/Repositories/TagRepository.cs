using Microsoft.EntityFrameworkCore;
using WebKoy.Bll.Repositories;
using WebKoy.Dal.Context;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Repositories;

public class TagRepository(AppDbContext db) : EfRepository<Tag>(db), ITagRepository
{
    public Task<List<Tag>> GetByNamesAsync(IReadOnlyCollection<string> names) =>
        Set.Where(t => names.Contains(t.Name)).ToListAsync();

    public async Task<IReadOnlyList<string>> GetPopularNamesAsync(int take) =>
        await Set.Where(t => t.Sites.Any()).OrderByDescending(t => t.Sites.Count).Take(take).Select(t => t.Name).ToListAsync();
}
