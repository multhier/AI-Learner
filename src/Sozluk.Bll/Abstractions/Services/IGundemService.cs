using Sozluk.Bll.Dtos;
using Sozluk.Bll.Enums;

namespace Sozluk.Bll.Abstractions.Services;

public interface IGundemService
{
    Task<IReadOnlyList<TopicSummaryDto>> GetAsync(GundemMode mode, CancellationToken ct = default);
}
