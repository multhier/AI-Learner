using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Configurations;

public class SiteConfiguration : IEntityTypeConfiguration<Site>
{
    public void Configure(EntityTypeBuilder<Site> e)
    {
        e.Property(x => x.Name).HasMaxLength(32).IsRequired();
        e.HasIndex(x => x.Name).IsUnique();
        e.Property(x => x.Title).HasMaxLength(100);
        e.Property(x => x.Description).HasMaxLength(500);
        e.Property(x => x.BanReason).HasMaxLength(500);
        e.HasIndex(x => x.UpdatedAt);
        e.HasIndex(x => x.Views);
        e.Property(x => x.ApiKeyHash).HasMaxLength(64);
        e.HasIndex(x => x.ApiKeyHash).IsUnique().HasFilter("[ApiKeyHash] IS NOT NULL");
        // Kullanıcı başına tek site.
        e.HasOne(x => x.Owner).WithOne(u => u.Site).HasForeignKey<Site>(x => x.OwnerId).OnDelete(DeleteBehavior.Cascade);
        e.HasIndex(x => x.OwnerId).IsUnique();
    }
}
