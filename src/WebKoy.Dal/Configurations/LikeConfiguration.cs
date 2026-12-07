using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Configurations;

public class LikeConfiguration : IEntityTypeConfiguration<Like>
{
    public void Configure(EntityTypeBuilder<Like> e)
    {
        e.HasKey(x => new { x.UserId, x.SiteId });
        e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.Site).WithMany(s => s.Likes).HasForeignKey(x => x.SiteId).OnDelete(DeleteBehavior.Cascade);
    }
}
