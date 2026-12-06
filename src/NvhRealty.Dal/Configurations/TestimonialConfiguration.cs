using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Configurations;

public sealed class TestimonialConfiguration : IEntityTypeConfiguration<Testimonial>
{
    public void Configure(EntityTypeBuilder<Testimonial> b)
    {
        b.HasOne(x => x.Agent).WithMany(a => a.Testimonials).HasForeignKey(x => x.AgentId).OnDelete(DeleteBehavior.SetNull);
    }
}
