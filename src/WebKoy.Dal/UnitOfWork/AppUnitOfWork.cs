using Microsoft.EntityFrameworkCore;
using WebKoy.Bll.Repositories;
using WebKoy.Dal.Context;
using WebKoy.Dal.Repositories;

namespace WebKoy.Dal.UnitOfWork;

/// <summary>
/// Unit of Work: tüm repository'ler aynı (istek kapsamlı) <see cref="AppDbContext"/>'i paylaşır.
/// Repository'ler tembel (lazy) oluşturulur; değişiklikler tek <see cref="SaveChangesAsync"/> ile yazılır.
/// DbContext'in ömrünü DI kapsayıcısı (scoped) yönetir; Unit of Work onu kapatmaz.
/// </summary>
public sealed class AppUnitOfWork(AppDbContext db) : IAppUnitOfWork
{
    private ISiteRepository? _sites;
    private ISiteFileRepository? _siteFiles;
    private ITagRepository? _tags;
    private ISiteTagRepository? _siteTags;
    private IFollowRepository? _follows;
    private ILikeRepository? _likes;
    private ICommentRepository? _comments;
    private IReportRepository? _reports;
    private IChatConversationRepository? _chatConversations;
    private IChatMessageRepository? _chatMessages;

    public ISiteRepository Sites => _sites ??= new SiteRepository(db);
    public ISiteFileRepository SiteFiles => _siteFiles ??= new SiteFileRepository(db);
    public ITagRepository Tags => _tags ??= new TagRepository(db);
    public ISiteTagRepository SiteTags => _siteTags ??= new SiteTagRepository(db);
    public IFollowRepository Follows => _follows ??= new FollowRepository(db);
    public ILikeRepository Likes => _likes ??= new LikeRepository(db);
    public ICommentRepository Comments => _comments ??= new CommentRepository(db);
    public IReportRepository Reports => _reports ??= new ReportRepository(db);
    public IChatConversationRepository ChatConversations => _chatConversations ??= new ChatConversationRepository(db);
    public IChatMessageRepository ChatMessages => _chatMessages ??= new ChatMessageRepository(db);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken ct = default)
    {
        // İç içe çağrı ya da transaction desteklemeyen sağlayıcı (testlerdeki InMemory): doğrudan çalıştır.
        if (!db.Database.IsRelational() || db.Database.CurrentTransaction is not null)
        {
            await operation(ct);
            return;
        }

        // EnableRetryOnFailure ile birlikte elle transaction açmak için execution strategy gerekir.
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync(ct);
            await operation(ct);
            await tx.CommitAsync(ct);
        });
    }
}
