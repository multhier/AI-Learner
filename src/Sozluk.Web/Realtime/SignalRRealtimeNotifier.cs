using Microsoft.AspNetCore.SignalR;
using Sozluk.Bll.Abstractions.Infrastructure;
using Sozluk.Bll.Dtos;
using Sozluk.Web.Formatting;
using Sozluk.Web.Hubs;

namespace Sozluk.Web.Realtime;

/// <summary>
/// Bll'deki IRealtimeNotifier portunun SignalR adaptörü.
/// Bll "bir entry düzenlendi" der; bunun tarayıcılara nasıl iletileceğini yalnızca burası bilir.
/// </summary>
public sealed class SignalRRealtimeNotifier(
    IHubContext<SozlukHub> sozluk,
    IHubContext<ChatHub> chat,
    IEntryFormatter formatter) : IRealtimeNotifier
{
    public Task EntryAddedAsync(EntryDto entry) =>
        sozluk.Clients.Group(SozlukHub.TopicGroup(entry.TopicId))
            .SendAsync("entryAdded", new { id = entry.Id, topicId = entry.TopicId, authorId = entry.AuthorId });

    public Task EntryUpdatedAsync(EntryDto entry) =>
        sozluk.Clients.Group(SozlukHub.TopicGroup(entry.TopicId))
            .SendAsync("entryUpdated", new
            {
                id = entry.Id,
                raw = entry.Content,
                html = formatter.FormatToString(entry.Content),
                updatedAt = entry.UpdatedAt
            });

    public Task EntryDeletedAsync(int topicId, int entryId) =>
        sozluk.Clients.Group(SozlukHub.TopicGroup(topicId)).SendAsync("entryDeleted", new { id = entryId });

    public Task VoteChangedAsync(VoteResultDto result) =>
        sozluk.Clients.Group(SozlukHub.TopicGroup(result.TopicId))
            .SendAsync("voteChanged", new { id = result.EntryId, up = result.UpVotes, down = result.DownVotes });

    public Task ChatMessageAddedAsync(ChatMessageDto message) => chat.Clients.All.SendAsync("chatMessage", message);

    public Task ChatMessageUpdatedAsync(ChatMessageDto message) => chat.Clients.All.SendAsync("chatMessageUpdated", message);

    public Task PrivateMessageAddedAsync(MessageDto message) =>
        chat.Clients.Users(message.SenderId.ToString(), message.ReceiverId.ToString()).SendAsync("privateMessage", message);

    public Task PrivateMessageUpdatedAsync(MessageDto message) =>
        chat.Clients.Users(message.SenderId.ToString(), message.ReceiverId.ToString()).SendAsync("privateMessageUpdated", message);
}
