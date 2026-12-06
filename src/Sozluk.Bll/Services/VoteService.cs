using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Infrastructure;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Dtos;
using Sozluk.Core.Results;
using Sozluk.Model.Entities;

namespace Sozluk.Bll.Services;

public sealed class VoteService(ISozlukUnitOfWork uow, IRealtimeNotifier notifier) : IVoteService
{
    public async Task<Result<VoteResultDto>> VoteAsync(int actorId, int entryId, short value, CancellationToken ct = default)
    {
        if (value is not (1 or -1)) return Result<VoteResultDto>.Invalid("geçersiz oy");

        var actor = await uow.Authors.GetByIdAsync(actorId, ct);
        if (actor == null || !actor.CanWrite) return Result<VoteResultDto>.Forbidden("oy verme yetkin yok");

        var entry = await uow.Entries.GetByIdAsync(entryId, ct);
        if (entry == null || entry.IsDeleted) return Result<VoteResultDto>.NotFound("böyle bir entry yok");
        if (entry.AuthorId == actorId) return Result<VoteResultDto>.Invalid("kendi entry'ne oy veremezsin");

        var vote = await uow.Votes.GetAsync(entryId, actorId, ct);
        short mine;
        if (vote == null)
        {
            await uow.Votes.AddAsync(new Vote { EntryId = entryId, AuthorId = actorId, Value = value }, ct);
            entry.ApplyVote(value, +1);
            mine = value;
        }
        else if (vote.Value == value)
        {
            uow.Votes.Remove(vote);
            entry.ApplyVote(value, -1);
            mine = 0;
        }
        else
        {
            entry.ApplyVote(vote.Value, -1);
            entry.ApplyVote(value, +1);
            vote.Value = value;
            mine = value;
        }
        await uow.SaveChangesAsync(ct);

        var result = new VoteResultDto(entry.Id, entry.TopicId, entry.UpVotes, entry.DownVotes, mine);
        await notifier.VoteChangedAsync(result);
        return Result<VoteResultDto>.Ok(result);
    }
}
