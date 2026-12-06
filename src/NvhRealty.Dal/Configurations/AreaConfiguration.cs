using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Configurations;

public sealed class AreaConfiguration : IEntityTypeConfiguration<Area>
{
    public void Configure(EntityTypeBuilder<Area> b)
    {
        b.HasIndex(x => x.Name).IsUnique();
        b.HasMany(x => x.Neighborhoods).WithOne(n => n.Area!).HasForeignKey(n => n.AreaId).OnDelete(DeleteBehavior.Cascade);
    }
}
