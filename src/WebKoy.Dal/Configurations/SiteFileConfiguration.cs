using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Configurations;

public class SiteFileConfiguration : IEntityTypeConfiguration<SiteFile>
{
    public void Configure(EntityTypeBuilder<SiteFile> e)
    {
        e.Property(x => x.Path).HasMaxLength(400).IsRequired();
        e.Property(x => x.Sha1).HasMaxLength(40).IsUnicode(false);
        e.HasIndex(x => new { x.SiteId, x.Path }).IsUnique();
        e.HasOne(x => x.Site).WithMany(s => s.Files).HasForeignKey(x => x.SiteId).OnDelete(DeleteBehavior.Cascade);
    }
}
