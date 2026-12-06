using Sozluk.Bll.Dtos;
using Sozluk.Core.Abstractions;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Abstractions.Repositories;

public interface IReportRepository : IRepository<Report>
{
    Task<IReadOnlyList<ReportDto>> ListOpenAsync(int take, CancellationToken ct = default);
}
