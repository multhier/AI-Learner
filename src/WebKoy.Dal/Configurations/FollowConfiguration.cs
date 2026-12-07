using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Configurations;

/// <summary>Kullanıcı tarafı NoAction: SQL Server çoklu cascade yolu hatasını önler; AccountService temizler.</summary>
public class FollowConfiguration : IEntityTypeConfiguration<Follow>
{
    public void Configure(EntityTypeBuilder<Follow> e)
    {
        e.HasKey(x => new { x.UserId, x.SiteId });
        e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.Site).WithMany(s => s.Followers).HasForeignKey(x => x.SiteId).OnDelete(DeleteBehavior.Cascade);
    }
}
