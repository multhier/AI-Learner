using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Configurations;

public sealed class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> b)
    {
        b.Property(x => x.Nick).HasMaxLength(40).IsRequired();
        b.HasIndex(x => x.Nick).IsUnique();
        b.Property(x => x.Bio).HasMaxLength(1000);
        b.Property(x => x.Role).HasConversion<int>();
        b.Ignore(x => x.IsModerator);
        b.Ignore(x => x.CanWrite);
    }
}
