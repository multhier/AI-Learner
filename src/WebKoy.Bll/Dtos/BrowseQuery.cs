namespace WebKoy.Bll.Dtos;

public sealed record BrowseQuery(string Sort, string? Tag, string? Search, int Page, int PageSize);

public static class BrowseSorts
{
    public const string Default = "last_updated";

    public static readonly IReadOnlyList<(string Key, string Label)> All =
    [
        ("last_updated", "Son güncellenen"), ("most_followed", "En çok takip edilen"), ("views", "En çok görüntülenen"),
        ("likes", "En çok beğenilen"), ("newest", "En yeni"), ("oldest", "En eski"), ("random", "Rastgele"),
    ];

    public static string Normalize(string? sort) => All.Any(s => s.Key == sort) ? sort! : Default;
}
