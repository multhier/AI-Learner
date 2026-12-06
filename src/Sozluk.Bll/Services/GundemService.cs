using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Common;
using Sozluk.Bll.Dtos;
using Sozluk.Bll.Enums;
using Sozluk.Core.Abstractions;

namespace Sozluk.Bll.Services;

public sealed class GundemService(ISozlukUnitOfWork uow, IClock clock) : IGundemService
{
    public Task<IReadOnlyList<TopicSummaryDto>> GetAsync(GundemMode mode, CancellationToken ct = default)
    {
        var now = clock.UtcNow;
        return mode switch
        {
            GundemMode.Bugun => uow.Topics.GetActiveAsync(now.Date, now, false, PageSizes.Gundem, ct),
            GundemMode.Dun => uow.Topics.GetActiveAsync(now.Date.AddDays(-1), now.Date, false, PageSizes.Gundem, ct),
            _ => uow.Topics.GetActiveAsync(now.AddDays(-1), now, true, PageSizes.Gundem, ct)
        };
    }
}
