namespace Sozluk.Bll.Dtos;

public sealed record ReportDto(
    int Id, int EntryId, int TopicId, string TopicTitle, string TopicSlug,
    string EntryAuthorNick, string EntryContent, bool EntryDeleted,
    string ReporterNick, string Reason, DateTime CreatedAt);
