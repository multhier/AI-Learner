using Microsoft.EntityFrameworkCore;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Repositories;
using WebKoy.Dal.Context;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Repositories;

public class ReportRepository(AppDbContext db) : EfRepository<Report>(db), IReportRepository
{
    public async Task<IReadOnlyList<ReportDto>> ListAsync(bool resolved, int take) =>
        await Set.AsNoTracking().Where(r => r.Resolved == resolved)
            .OrderByDescending(r => r.CreatedAt).Take(take)
            .Select(r => new ReportDto(r.Id, r.Site.Name, r.Site.IsBanned, r.Reporter != null ? r.Reporter.UserName : null, r.Reason, r.Details, r.CreatedAt))
            .ToListAsync();

    public Task<List<Report>> GetOpenForSiteAsync(int siteId) => Set.Where(r => r.SiteId == siteId && !r.Resolved).ToListAsync();
    public Task<List<Report>> GetByReporterAsync(string reporterId) => Set.Where(r => r.ReporterId == reporterId).ToListAsync();
}
