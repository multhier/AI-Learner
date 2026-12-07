using WebKoy.Bll.Dtos;

namespace WebKoy.Web.Models.ViewModels;

public class BrowseViewModel
{
    public IReadOnlyList<SiteCardDto> Sites { get; set; } = [];
    public string Sort { get; set; } = BrowseSorts.Default;
    public string? Tag { get; set; }
    public string? Query { get; set; }
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; }
    public IReadOnlyList<string> PopularTags { get; set; } = [];

    public static BrowseViewModel From(BrowseResultDto r) => new()
    {
        Sites = r.Sites.Items,
        Sort = r.Query.Sort,
        Tag = r.Query.Tag,
        Query = r.Query.Search,
        Page = r.Sites.Page,
        TotalPages = r.Sites.TotalPages,
        PopularTags = r.PopularTags,
    };
}
