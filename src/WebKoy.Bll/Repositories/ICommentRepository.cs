using WebKoy.Core.Data;
using WebKoy.Bll.Dtos;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Repositories;

public interface ICommentRepository : IRepository<Comment>
{
    Task<IReadOnlyList<CommentDto>> GetForSiteAsync(int siteId, int take);
    Task<Comment?> GetWithSiteAsync(int id);
    Task<List<Comment>> GetByAuthorAsync(string authorId);
}
