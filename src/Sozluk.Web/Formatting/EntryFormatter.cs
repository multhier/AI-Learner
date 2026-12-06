using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Html;

namespace Sozluk.Web.Formatting;

/// <summary>
/// Önce tüm metin HTML-encode edilir (XSS koruması), sonra sözlük işaretlemeleri uygulanır:
/// (bkz: başlık), `hede`, (ara: kelime), #123 ve http(s) linkleri.
/// </summary>
public sealed partial class EntryFormatter : IEntryFormatter
{
    public IHtmlContent Format(string? content) => new HtmlString(FormatToString(content));

    public string FormatToString(string? content)
    {
        var html = WebUtility.HtmlEncode(content ?? "");

        html = Bkz().Replace(html, m => $"(bkz: {TopicLink(Decode(m).Trim('`').Trim())})");
        html = Ara().Replace(html, m =>
        {
            var q = Decode(m);
            return $"(ara: <a href=\"/ara?q={Uri.EscapeDataString(q)}&amp;mode=liste\">{WebUtility.HtmlEncode(q)}</a>)";
        });
        html = Hede().Replace(html, m => TopicLink(Decode(m)));
        html = Url().Replace(html, m =>
        {
            var url = m.Value;
            var text = url.Length > 60 ? url[..57] + "..." : url;
            return $"<a href=\"{url}\" rel=\"nofollow noopener\" target=\"_blank\">{text}</a>";
        });
        html = EntryRef().Replace(html, m => $"{m.Groups[1].Value}<a href=\"/entry/{m.Groups[2].Value}\">#{m.Groups[2].Value}</a>");

        return html.Replace("\r\n", "\n").Replace("\n", "<br>");
    }

    private static string Decode(Match m) => WebUtility.HtmlDecode(m.Groups[1].Value).Trim();

    private static string TopicLink(string title) =>
        $"<a href=\"/ara?q={Uri.EscapeDataString(title)}\">{WebUtility.HtmlEncode(title)}</a>";

    [GeneratedRegex(@"\(bkz:\s*([^()\n]{1,100})\)", RegexOptions.IgnoreCase)]
    private static partial Regex Bkz();

    [GeneratedRegex(@"\(ara:\s*([^()\n]{1,100})\)", RegexOptions.IgnoreCase)]
    private static partial Regex Ara();

    [GeneratedRegex(@"`([^`\n]{1,100})`")]
    private static partial Regex Hede();

    [GeneratedRegex(@"(?<![=""'>])https?://[^\s<""']+")]
    private static partial Regex Url();

    [GeneratedRegex(@"(^|[\s(])#(\d{1,10})\b")]
    private static partial Regex EntryRef();
}
