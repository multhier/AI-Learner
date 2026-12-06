using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Configurations;

public sealed class EntryConfiguration : IEntityTypeConfiguration<Entry>
{
    public void Configure(EntityTypeBuilder<Entry> b)
    {
        b.Property(x => x.Content).HasMaxLength(Entry.MaxLength).IsRequired();
        b.Ignore(x => x.Score);
        b.HasIndex(x => new { x.TopicId, x.CreatedAt });
        b.HasIndex(x => new { x.AuthorId, x.CreatedAt });
        b.HasIndex(x => x.CreatedAt);
        b.HasOne(x => x.Topic).WithMany(t => t.Entries)
            .HasForeignKey(x => x.TopicId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Author).WithMany(a => a.Entries)
            .HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
    }
}
