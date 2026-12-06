using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Repositories;
using Sozluk.Core.Abstractions;
using Sozluk.Dal.Context;
using Sozluk.Dal.Repositories;

namespace Sozluk.Dal.UnitOfWork;

/// <summary>
/// Unit of Work gerçekleştirimi. Repository'ler ilk erişildiklerinde (lazy) oluşturulur
/// ve hepsi aynı DbContext'i paylaşır; SaveChangesAsync tüm değişiklikleri birlikte kaydeder.
/// </summary>
public sealed class SozlukUnitOfWork(SozlukDbContext db) : ISozlukUnitOfWork
{
    private IAuthorRepository? _authors;
    private ITopicRepository? _topics;
    private IEntryRepository? _entries;
    private IVoteRepository? _votes;
    private IFavoriteRepository? _favorites;
    private IMessageRepository? _messages;
    private IReportRepository? _reports;
    private IChatMessageRepository? _chatMessages;

    public IAuthorRepository Authors => _authors ??= new AuthorRepository(db);
    public ITopicRepository Topics => _topics ??= new TopicRepository(db);
    public IEntryRepository Entries => _entries ??= new EntryRepository(db);
    public IVoteRepository Votes => _votes ??= new VoteRepository(db);
    public IFavoriteRepository Favorites => _favorites ??= new FavoriteRepository(db);
    public IMessageRepository Messages => _messages ??= new MessageRepository(db);
    public IReportRepository Reports => _reports ??= new ReportRepository(db);
    public IChatMessageRepository ChatMessages => _chatMessages ??= new ChatMessageRepository(db);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);

    public async Task<ITransaction> BeginTransactionAsync(CancellationToken ct = default) =>
        new EfTransaction(await db.Database.BeginTransactionAsync(ct));
}
