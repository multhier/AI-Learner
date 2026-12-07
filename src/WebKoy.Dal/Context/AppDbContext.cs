using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebKoy.Model.Entities;

namespace WebKoy.Dal.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<SiteFile> SiteFiles => Set<SiteFile>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<SiteTag> SiteTags => Set<SiteTag>();
    public DbSet<Follow> Follows => Set<Follow>();
    public DbSet<Like> Likes => Set<Like>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<ChatConversation> ChatConversations => Set<ChatConversation>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Her entity'nin eşlemesi Configurations klasöründe kendi sınıfındadır (Single Responsibility).
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
