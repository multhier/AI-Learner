using Sozluk.Bll.Dtos;
using Sozluk.Core.Abstractions;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Abstractions.Repositories;

public interface IAuthorRepository : IRepository<Author>
{
    Task<Author?> GetByNickAsync(string nick, CancellationToken ct = default);

    Task<AuthorProfileDto?> GetProfileAsync(string nick, CancellationToken ct = default);

    Task<IReadOnlyList<CaylakDto>> ListCaylaklarAsync(int take, CancellationToken ct = default);
}
