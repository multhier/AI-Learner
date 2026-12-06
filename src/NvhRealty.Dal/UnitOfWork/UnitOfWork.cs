using Microsoft.EntityFrameworkCore;
using NvhRealty.Bll.Repositories;
using NvhRealty.Bll.UnitOfWork;
using NvhRealty.Core.Entities;
using NvhRealty.Core.Repositories;
using NvhRealty.Dal.Context;
using NvhRealty.Dal.Repositories;

namespace NvhRealty.Dal.UnitOfWork;

/// <summary>
/// Unit of Work: tüm repository'ler aynı <see cref="AppDbContext"/> örneğini paylaşır,
/// değişiklikler <see cref="SaveChangesAsync"/> ile tek seferde kaydedilir.
/// Repository'ler ihtiyaç duyulduğunda (lazy) oluşturulur.
/// </summary>
public sealed class UnitOfWork : IAppUnitOfWork
{
    private readonly AppDbContext _db;
    private readonly Dictionary<Type, object> _repositories = new();

    public UnitOfWork(AppDbContext db) => _db = db;

    public IListingRepository Listings => Get(() => new ListingRepository(_db));
    public IAgentRepository Agents => Get(() => new AgentRepository(_db));
    public IAreaRepository Areas => Get(() => new AreaRepository(_db));
    public IPostRepository Posts => Get(() => new PostRepository(_db));
    public ITestimonialRepository Testimonials => Get(() => new TestimonialRepository(_db));
    public IContactMessageRepository ContactMessages => Get(() => new ContactMessageRepository(_db));
    public IChatConversationRepository ChatConversations => Get(() => new ChatConversationRepository(_db));

    public IRepository<TEntity> Repository<TEntity>() where TEntity : class, IEntity =>
        Get<IRepository<TEntity>>(() => new Repository<TEntity>(_db));

    private T Get<T>(Func<T> factory) where T : class
    {
        if (_repositories.TryGetValue(typeof(T), out var repo)) return (T)repo;
        var created = factory();
        _repositories[typeof(T)] = created;
        return created;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken ct = default)
    {
        // InMemory sağlayıcısı (testler) transaction desteklemez: işi doğrudan çalıştır.
        if (!_db.Database.IsRelational() || _db.Database.CurrentTransaction is not null)
        {
            await work(ct);
            await _db.SaveChangesAsync(ct);
            return;
        }

        // EnableRetryOnFailure ile uyumlu olması için işlem, yürütme stratejisi içinde açılır.
        var strategy = _db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async token =>
        {
            await using var tx = await _db.Database.BeginTransactionAsync(token);
            try
            {
                await work(token);
                await _db.SaveChangesAsync(token);
                await tx.CommitAsync(token);
            }
            catch
            {
                await tx.RollbackAsync(token);
                _db.ChangeTracker.Clear();
                throw;
            }
        }, ct);
    }

    public void Dispose() { /* DbContext'in ömrünü DI konteyneri yönetir. */ }
}
