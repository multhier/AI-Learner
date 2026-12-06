using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NvhRealty.Dal.Identity;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Configurations;

public sealed class FavoriteListingConfiguration : IEntityTypeConfiguration<FavoriteListing>
{
    public void Configure(EntityTypeBuilder<FavoriteListing> b)
    {
        b.HasIndex(x => new { x.UserId, x.ListingId }).IsUnique();
        b.HasOne(x => x.Listing).WithMany().HasForeignKey(x => x.ListingId).OnDelete(DeleteBehavior.Cascade);
        // Domain'de navigasyon yok; ilişki yalnızca veritabanında (Identity kullanıcısı silinince favorileri de silinir).
        b.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
