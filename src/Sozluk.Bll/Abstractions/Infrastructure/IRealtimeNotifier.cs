using Sozluk.Bll.Dtos;

namespace Sozluk.Bll.Abstractions.Infrastructure;

/// <summary>
/// Canlı bildirim portu (Dependency Inversion). Bll yalnızca bu arayüzü bilir;
/// SignalR ile gerçekleştirimi Web katmanındadır.
/// </summary>
public interface IRealtimeNotifier
{
    Task EntryAddedAsync(EntryDto entry);
    Task EntryUpdatedAsync(EntryDto entry);
    Task EntryDeletedAsync(int topicId, int entryId);
    Task VoteChangedAsync(VoteResultDto result);

    Task ChatMessageAddedAsync(ChatMessageDto message);
    Task ChatMessageUpdatedAsync(ChatMessageDto message);

    Task PrivateMessageAddedAsync(MessageDto message);
    Task PrivateMessageUpdatedAsync(MessageDto message);
}
