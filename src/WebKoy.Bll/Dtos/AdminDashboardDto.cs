namespace WebKoy.Bll.Dtos;

public sealed record AdminDashboardDto(int SiteCount, int BannedCount, int UnreadChats, IReadOnlyList<ReportDto> Reports);
