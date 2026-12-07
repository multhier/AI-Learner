using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Configurations;

public class SiteTagConfiguration : IEntityTypeConfiguration<SiteTag>
{
    public void Configure(EntityTypeBuilder<SiteTag> e)
    {
        e.HasKey(x => new { x.SiteId, x.TagId });
        e.HasOne(x => x.Site).WithMany(s => s.Tags).HasForeignKey(x => x.SiteId).OnDelete(DeleteBehavior.Cascade);
        e.HasOne(x => x.Tag).WithMany(t => t.Sites).HasForeignKey(x => x.TagId).OnDelete(DeleteBehavior.Cascade);
    }
}
