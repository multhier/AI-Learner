using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sozluk.Dal.Identity;
using Sozluk.Model.Entities;

namespace Sozluk.Dal.Context;

/// <summary>
/// Uygulamanın tek DbContext'i: Identity tabloları + sözlük tabloları.
/// Tablo ayarları Configurations klasöründeki IEntityTypeConfiguration sınıflarındadır.
/// </summary>
public class SozlukDbContext(DbContextOptions<SozlukDbContext> options)
    : IdentityDbContext<AppUser, AppRole, int>(options)
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Entry> Entries => Set<Entry>();
    public DbSet<Vote> Votes => Set<Vote>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Report> Reports => Set<Report>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(SozlukDbContext).Assembly);
    }
}
