namespace Sozluk.Bll.Dtos;

public sealed record TopicDto(int Id, string Title, string Slug, int EntryCount, bool IsLocked, DateTime CreatedAt);
