using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Configurations;

public sealed class NeighborhoodConfiguration : IEntityTypeConfiguration<Neighborhood>
{
    public void Configure(EntityTypeBuilder<Neighborhood> b)
    {
        b.HasIndex(x => new { x.AreaId, x.Name }).IsUnique();
    }
}
