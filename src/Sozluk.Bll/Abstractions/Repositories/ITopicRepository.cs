using Sozluk.Bll.Dtos;
using Sozluk.Core.Abstractions;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Abstractions.Repositories;

public interface ITopicRepository : IRepository<Topic>
{
    Task<Topic?> GetByTitleAsync(string title, CancellationToken ct = default);

    Task<IReadOnlyList<TopicSummaryDto>> SearchAsync(string term, int take, CancellationToken ct = default);

    /// <summary>Verilen aralıkta entry alan başlıklar. orderByCount=false ise son entry'ye göre sıralanır.</summary>
    Task<IReadOnlyList<TopicSummaryDto>> GetActiveAsync(DateTime from, DateTime to, bool orderByCount, int take, CancellationToken ct = default);
}
