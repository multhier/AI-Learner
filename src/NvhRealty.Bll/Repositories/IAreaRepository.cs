using NvhRealty.Core.Repositories;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Repositories;

public interface IAreaRepository : IRepository<Area>
{
    /// <summary>Bölgeler, semtleriyle birlikte (semt seçici için).</summary>
    Task<IReadOnlyList<Area>> GetWithNeighborhoodsAsync(CancellationToken ct = default);
}
