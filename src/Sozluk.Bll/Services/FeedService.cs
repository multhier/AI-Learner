using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Common;
using Sozluk.Bll.Dtos;
using Sozluk.Core.Abstractions;

namespace Sozluk.Bll.Services;

public sealed class FeedService(ISozlukUnitOfWork uow, IClock clock) : IFeedService
{
    public async Task<IReadOnlyList<EntryDto>> GetTodayBestAsync(int? viewerId, CancellationToken ct = default)
    {
        var now = clock.UtcNow;
        var best = await uow.Entries.GetBestAsync(now.AddDays(-1), now, PageSizes.Feed, viewerId, ct);
        return best.Count > 0 ? best : await uow.Entries.GetLatestAsync(PageSizes.Feed, viewerId, ct);
    }

    public Task<IReadOnlyList<EntryDto>> GetYesterdayBestAsync(int? viewerId, CancellationToken ct = default)
    {
        var today = clock.UtcNow.Date;
        return uow.Entries.GetBestAsync(today.AddDays(-1), today, PageSizes.Search, viewerId, ct);
    }

    public Task<int?> GetRandomEntryIdAsync(CancellationToken ct = default) => uow.Entries.GetRandomIdAsync(ct);
}
