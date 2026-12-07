namespace WebKoy.Model.Rules;

/// <summary>Kullanıcının yazdığı etiket metnini normalleştirir: küçük harf, tekrarsız, en fazla 5 etiket.</summary>
public static class TagRules
{
    public const int MaxTagsPerSite = 5;
    public const int MinLength = 2;
    public const int MaxLength = 25;

    public static IReadOnlyList<string> Parse(string? input) =>
        (input ?? "").Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(t => t.TrimStart('#').ToLowerInvariant())
            .Where(t => t.Length is >= MinLength and <= MaxLength && t.All(ch => char.IsLetterOrDigit(ch) || ch == '-'))
            .Distinct()
            .Take(MaxTagsPerSite)
            .ToList();
}
