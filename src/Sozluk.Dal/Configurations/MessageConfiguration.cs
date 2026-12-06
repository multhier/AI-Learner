using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Configurations;

public sealed class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> b)
    {
        b.Property(x => x.Body).HasMaxLength(Message.MaxLength).IsRequired();
        b.HasIndex(x => new { x.ReceiverId, x.IsRead });
        b.HasIndex(x => new { x.SenderId, x.ReceiverId, x.CreatedAt });
        b.HasOne(x => x.Sender).WithMany()
            .HasForeignKey(x => x.SenderId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Receiver).WithMany()
            .HasForeignKey(x => x.ReceiverId).OnDelete(DeleteBehavior.Restrict);
    }
}
