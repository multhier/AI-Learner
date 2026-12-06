using Sozluk.Core.Abstractions;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Abstractions.Repositories;

public interface IVoteRepository : IRepository<Vote>
{
    Task<Vote?> GetAsync(int entryId, int authorId, CancellationToken ct = default);
}
