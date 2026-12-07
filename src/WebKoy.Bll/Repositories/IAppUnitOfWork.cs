using WebKoy.Core.Data;

namespace WebKoy.Bll.Repositories;

/// <summary>
/// Uygulamanın Unit of Work'ü: tüm repository'ler aynı veritabanı bağlamını paylaşır,
/// değişiklikler <see cref="IUnitOfWork.SaveChangesAsync"/> ile tek seferde kaydedilir.
/// </summary>
public interface IAppUnitOfWork : IUnitOfWork
{
    ISiteRepository Sites { get; }
    ISiteFileRepository SiteFiles { get; }
    ITagRepository Tags { get; }
    ISiteTagRepository SiteTags { get; }
    IFollowRepository Follows { get; }
    ILikeRepository Likes { get; }
    ICommentRepository Comments { get; }
    IReportRepository Reports { get; }
    IChatConversationRepository ChatConversations { get; }
    IChatMessageRepository ChatMessages { get; }
}
