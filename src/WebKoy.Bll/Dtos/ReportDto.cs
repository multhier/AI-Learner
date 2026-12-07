using WebKoy.Model.Enums;

namespace WebKoy.Bll.Dtos;

public sealed record ReportDto(int Id, string SiteName, bool SiteIsBanned, string? ReporterName, ReportReason Reason, string? Details, DateTime CreatedAt);
