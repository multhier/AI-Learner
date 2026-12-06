using NvhRealty.Core.Repositories;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Repositories;

public interface IContactMessageRepository : IRepository<ContactMessage>
{
    Task<IReadOnlyList<ContactMessage>> GetLatestWithRelationsAsync(int count, CancellationToken ct = default);
}
