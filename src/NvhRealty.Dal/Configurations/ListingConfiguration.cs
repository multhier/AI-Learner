using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Configurations;

public sealed class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> b)
    {
        b.Ignore(x => x.IsCommercial);
        b.Ignore(x => x.DisplayTitle);

        b.Property(x => x.Price).HasPrecision(18, 2);
        b.Property(x => x.Bathrooms).HasPrecision(4, 1);
        b.Property(x => x.MonthlyExpense).HasPrecision(18, 2);
        b.Property(x => x.Latitude).HasPrecision(9, 6);
        b.Property(x => x.Longitude).HasPrecision(9, 6);

        b.HasIndex(x => new { x.ListingType, x.Status, x.Price });
        b.HasIndex(x => x.ListedOn);

        b.HasOne(x => x.Neighborhood).WithMany().HasForeignKey(x => x.NeighborhoodId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Agent).WithMany(a => a.Listings).HasForeignKey(x => x.AgentId).OnDelete(DeleteBehavior.SetNull);
        b.HasMany(x => x.Photos).WithOne(p => p.Listing!).HasForeignKey(p => p.ListingId).OnDelete(DeleteBehavior.Cascade);
    }
}
