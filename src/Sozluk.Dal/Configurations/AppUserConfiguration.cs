using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sozluk.Dal.Identity;

namespace Sozluk.Dal.Configurations;

public sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> b)
    {
        b.HasIndex(x => x.AuthorId).IsUnique();
        b.HasOne(x => x.Author).WithOne()
            .HasForeignKey<AppUser>(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
    }
}
