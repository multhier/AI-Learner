using WebKoy.Core.Data;
using WebKoy.Bll.Dtos;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Repositories;

public interface IReportRepository : IRepository<Report>
{
    Task<IReadOnlyList<ReportDto>> ListAsync(bool resolved, int take);
    Task<List<Report>> GetOpenForSiteAsync(int siteId);
    Task<List<Report>> GetByReporterAsync(string reporterId);
}
