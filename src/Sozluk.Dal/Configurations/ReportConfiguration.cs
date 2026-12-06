using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Configurations;

public sealed class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> b)
    {
        b.Property(x => x.Reason).HasMaxLength(Report.MaxReasonLength).IsRequired();
        b.HasIndex(x => x.IsResolved);
        b.HasOne(x => x.Entry).WithMany()
            .HasForeignKey(x => x.EntryId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Reporter).WithMany()
            .HasForeignKey(x => x.ReporterId).OnDelete(DeleteBehavior.Restrict);
    }
}
