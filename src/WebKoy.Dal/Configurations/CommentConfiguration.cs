using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Configurations;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> e)
    {
        e.Property(x => x.Body).HasMaxLength(1000).IsRequired();
        e.HasIndex(x => new { x.SiteId, x.CreatedAt });
        e.HasOne(x => x.Author).WithMany().HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.Site).WithMany(s => s.Comments).HasForeignKey(x => x.SiteId).OnDelete(DeleteBehavior.Cascade);
    }
}
