namespace Sozluk.Bll.Dtos;

public sealed record VoteResultDto(int EntryId, int TopicId, int UpVotes, int DownVotes, short MyVote);
