using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Configurations;

public sealed class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> b)
    {
        b.HasIndex(x => new { x.IsRead, x.CreatedAt });
        b.HasOne(x => x.Agent).WithMany().HasForeignKey(x => x.AgentId).OnDelete(DeleteBehavior.SetNull);
        // SQL Server aynı tabloya iki ayrı "cascade" yolu (Agent→ContactMessage ve Agent→Listing→ContactMessage)
        // kabul etmez. Bu yüzden ilan silinirken bağlı mesajların ListingId'si iş katmanında boşaltılır.
        b.HasOne(x => x.Listing).WithMany().HasForeignKey(x => x.ListingId).OnDelete(DeleteBehavior.ClientSetNull);
    }
}
