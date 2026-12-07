using WebKoy.Bll.Repositories;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Model.Entities;
using WebKoy.Model.Rules;

namespace WebKoy.Bll.Services;

public class TagService(IAppUnitOfWork uow) : ITagService
{
    public async Task ReplaceTagsAsync(Site site, string? tagInput)
    {
        var names = TagRules.Parse(tagInput);
        var tags = await uow.Tags.GetByNamesAsync(names.ToList());
        foreach (var n in names.Except(tags.Select(t => t.Name)))
        {
            var t = new Tag { Name = n };
            await uow.Tags.AddAsync(t);
            tags.Add(t);
        }

        uow.SiteTags.RemoveRange(await uow.SiteTags.GetForSiteAsync(site.Id));
        foreach (var t in tags)
            await uow.SiteTags.AddAsync(new SiteTag { SiteId = site.Id, Tag = t });
    }
}
