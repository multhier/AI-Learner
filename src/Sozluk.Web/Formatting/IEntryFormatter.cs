using Microsoft.AspNetCore.Html;

namespace Sozluk.Web.Formatting;

/// <summary>Entry metnini güvenli HTML'e çevirir (sunum katmanı sorumluluğu).</summary>
public interface IEntryFormatter
{
    IHtmlContent Format(string? content);

    string FormatToString(string? content);
}
