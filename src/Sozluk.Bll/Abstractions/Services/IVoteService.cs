using Sozluk.Bll.Dtos;
using Sozluk.Core.Results;

namespace Sozluk.Bll.Abstractions.Services;

public interface IVoteService
{
    /// <summary>value: +1 / -1. Aynı oy tekrar verilirse geri alınır, ters oy verilirse değiştirilir.</summary>
    Task<Result<VoteResultDto>> VoteAsync(int actorId, int entryId, short value, CancellationToken ct = default);
}
