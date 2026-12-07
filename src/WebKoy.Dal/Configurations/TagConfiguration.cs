using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebKoy.Model.Entities;
using WebKoy.Model.Rules;

namespace WebKoy.Dal.Configurations;

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> e)
    {
        e.Property(x => x.Name).HasMaxLength(TagRules.MaxLength).IsRequired();
        e.HasIndex(x => x.Name).IsUnique();
    }
}
