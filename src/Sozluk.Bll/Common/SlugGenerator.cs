using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Sozluk.Bll.Abstractions.Services;

namespace Sozluk.Bll.Common;

public sealed partial class SlugGenerator : ISlugGenerator
{
    private static readonly CultureInfo Turkish = new("tr-TR");

    public string NormalizeTitle(string? title)
    {
        var t = Spaces().Replace((title ?? "").Trim().ToLower(Turkish), " ");
        return t.Length > 100 ? t[..100].TrimEnd() : t;
    }

    public string CreateSlug(string title)
    {
        var sb = new StringBuilder();
        foreach (var c in NormalizeTitle(title))
        {
            sb.Append(c switch
            {
                'ç' => "c", 'ğ' => "g", 'ı' => "i", 'ö' => "o", 'ş' => "s", 'ü' => "u",
                'â' => "a", 'î' => "i", 'û' => "u",
                _ when char.IsAsciiLetterOrDigit(c) => c.ToString(),
                _ => "-"
            });
        }
        var s = Dashes().Replace(sb.ToString(), "-").Trim('-');
        if (s.Length > 120) s = s[..120].Trim('-');
        return s.Length == 0 ? "baslik" : s;
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();

    [GeneratedRegex(@"-+")]
    private static partial Regex Dashes();
}
