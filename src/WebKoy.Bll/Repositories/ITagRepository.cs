using WebKoy.Core.Data;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Repositories;

public interface ITagRepository : IRepository<Tag>
{
    Task<List<Tag>> GetByNamesAsync(IReadOnlyCollection<string> names);
    Task<IReadOnlyList<string>> GetPopularNamesAsync(int take);
}
