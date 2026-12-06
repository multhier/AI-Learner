using NvhRealty.Bll.Repositories;
using NvhRealty.Core.UnitOfWork;

namespace NvhRealty.Bll.UnitOfWork;

/// <summary>
/// Uygulamanın Unit of Work'ü: özel sorguları olan repository'leri tek noktadan sunar.
/// Diğer varlıklar için <see cref="IUnitOfWork.Repository{TEntity}"/> kullanılır.
/// Tüm repository'ler aynı DbContext'i paylaşır; <see cref="IUnitOfWork.SaveChangesAsync"/> hepsini tek seferde kaydeder.
/// </summary>
public interface IAppUnitOfWork : IUnitOfWork
{
    IListingRepository Listings { get; }
    IAgentRepository Agents { get; }
    IAreaRepository Areas { get; }
    IPostRepository Posts { get; }
    ITestimonialRepository Testimonials { get; }
    IContactMessageRepository ContactMessages { get; }
    IChatConversationRepository ChatConversations { get; }
}
