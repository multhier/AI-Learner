using Sozluk.Bll.Abstractions.Repositories;
using Sozluk.Core.Abstractions;

namespace Sozluk.Bll.Abstractions;

/// <summary>
/// Sözlüğe özel Unit of Work: tüm repository'ler aynı DbContext'i paylaşır,
/// SaveChangesAsync tek bir transaction içinde hepsini kaydeder.
/// </summary>
public interface ISozlukUnitOfWork : IUnitOfWork
{
    IAuthorRepository Authors { get; }
    ITopicRepository Topics { get; }
    IEntryRepository Entries { get; }
    IVoteRepository Votes { get; }
    IFavoriteRepository Favorites { get; }
    IMessageRepository Messages { get; }
    IReportRepository Reports { get; }
    IChatMessageRepository ChatMessages { get; }
}
