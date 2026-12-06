using System.Text.RegularExpressions;
using NvhRealty.Bll.Services.Interfaces;

namespace NvhRealty.Bll.Services;

public sealed partial class SlugGenerator : ISlugGenerator
{
    private static readonly Dictionary<char, string> TurkishMap = new()
    {
        ['ç'] = "c", ['ğ'] = "g", ['ı'] = "i", ['ö'] = "o", ['ş'] = "s", ['ü'] = "u",
        ['Ç'] = "c", ['Ğ'] = "g", ['İ'] = "i", ['Ö'] = "o", ['Ş'] = "s", ['Ü'] = "u"
    };

    public string Generate(string text)
    {
        var s = string.Concat((text ?? "").Select(c => TurkishMap.TryGetValue(c, out var r) ? r : c.ToString())).ToLowerInvariant();
        s = NonAlphanumeric().Replace(s, "-").Trim('-');
        if (s.Length > 200) s = s[..200].Trim('-');
        return s.Length == 0 ? Guid.NewGuid().ToString("N")[..8] : s;
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumeric();
}
