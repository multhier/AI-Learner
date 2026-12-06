namespace Sozluk.Web.Models;

public sealed record PagerViewModel(int Page, int TotalPages, string BaseUrl)
{
    public string UrlFor(int page) => BaseUrl + (BaseUrl.Contains('?') ? "&" : "?") + "p=" + page;
}
