using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NvhRealty.Dal.Identity;
using NvhRealty.Model.Entities;

namespace NvhRealty.Dal.Context;

/// <summary>
/// EF Core veritabanı bağlamı. Tablo ayarları her varlık için ayrı bir
/// IEntityTypeConfiguration sınıfındadır (Configurations klasörü).
/// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Area> Areas => Set<Area>();
    public DbSet<Neighborhood> Neighborhoods => Set<Neighborhood>();
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<ListingPhoto> ListingPhotos => Set<ListingPhoto>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<ContentPage> ContentPages => Set<ContentPage>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<CareerApplication> CareerApplications => Set<CareerApplication>();
    public DbSet<SearchAlert> SearchAlerts => Set<SearchAlert>();
    public DbSet<FavoriteListing> FavoriteListings => Set<FavoriteListing>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<ChatConversation> ChatConversations => Set<ChatConversation>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
