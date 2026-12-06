using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Configurations;

public sealed class ChatConversationConfiguration : IEntityTypeConfiguration<ChatConversation>
{
    public void Configure(EntityTypeBuilder<ChatConversation> b)
    {
        b.HasIndex(x => new { x.VisitorKey, x.IsClosed });
        b.HasIndex(x => x.LastMessageAt);
        b.HasMany(x => x.Messages).WithOne(m => m.Conversation!).HasForeignKey(m => m.ConversationId).OnDelete(DeleteBehavior.Cascade);
    }
}
