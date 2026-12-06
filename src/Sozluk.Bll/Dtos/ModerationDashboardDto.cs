namespace Sozluk.Bll.Dtos;

public sealed record ModerationDashboardDto(IReadOnlyList<ReportDto> OpenReports, IReadOnlyList<CaylakDto> Caylaklar);
