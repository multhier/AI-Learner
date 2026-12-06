namespace NvhRealty.Bll.Models;

/// <summary>Blog arşivi: yıl → ay → yazı başlıkları.</summary>
public sealed record PostArchiveItem(string Title, string Slug, DateTime PublishedOn);

public sealed record PostArchiveYear(int Year, IReadOnlyList<PostArchiveMonth> Months);

public sealed record PostArchiveMonth(int Month, IReadOnlyList<PostArchiveItem> Posts);
