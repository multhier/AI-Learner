using Microsoft.AspNetCore.SignalR;

namespace Sozluk.Web.Hubs;

/// <summary>
/// Başlık sayfalarının canlı güncellemesi. İstemci açtığı başlığın grubuna katılır;
/// yeni entry, düzenleme, silme ve oy değişiklikleri o gruba yayınlanır.
/// </summary>
public sealed class SozlukHub : Hub
{
    public static string TopicGroup(int topicId) => $"topic-{topicId}";

    public Task JoinTopic(int topicId) => Groups.AddToGroupAsync(Context.ConnectionId, TopicGroup(topicId));

    public Task LeaveTopic(int topicId) => Groups.RemoveFromGroupAsync(Context.ConnectionId, TopicGroup(topicId));
}
