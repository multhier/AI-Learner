using Sozluk.Bll.Dtos;

namespace Sozluk.Bll.Abstractions.Services;

/// <summary>Ana sayfa akışları: bugünün/dünün en beğenilenleri, rastgele entry.</summary>
public interface IFeedService
{
    Task<IReadOnlyList<EntryDto>> GetTodayBestAsync(int? viewerId, CancellationToken ct = default);

    Task<IReadOnlyList<EntryDto>> GetYesterdayBestAsync(int? viewerId, CancellationToken ct = default);

    Task<int?> GetRandomEntryIdAsync(CancellationToken ct = default);
}
