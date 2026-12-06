using Microsoft.AspNetCore.SignalR;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Core.Results;
using Sozluk.Web.Extensions;
using Sozluk.Web.Realtime;

namespace Sozluk.Web.Hubs;

/// <summary>
/// Sağ alttaki sohbet paneli. Herkes genel odayı okuyabilir; yazmak, düzenlemek,
/// silmek ve özel mesaj için giriş gerekir. Kalıcılık ve kurallar Bll servislerindedir.
/// </summary>
public sealed class ChatHub(IChatService chat, IMessageService messages, IPresenceTracker presence) : Hub
{
    public override async Task OnConnectedAsync()
    {
        if (Context.User?.IsSignedIn() == true)
        {
            presence.Connected(Context.ConnectionId, Context.User.Nick()!);
            await Clients.All.SendAsync("online", presence.OnlineNicks());
        }
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        presence.Disconnected(Context.ConnectionId);
        await Clients.All.SendAsync("online", presence.OnlineNicks());
        await base.OnDisconnectedAsync(exception);
    }

    public IReadOnlyList<string> Online() => presence.OnlineNicks();

    public async Task Send(string body) => Ensure(await chat.SendAsync(RequireAuthor(), body));

    public async Task Edit(int id, string body) => Ensure(await chat.EditAsync(RequireAuthor(), id, body));

    public async Task Delete(int id) => Ensure(await chat.DeleteAsync(RequireAuthor(), id));

    public async Task SendPrivate(string toNick, string body) => Ensure(await messages.SendAsync(RequireAuthor(), toNick, body));

    public async Task EditPrivate(int id, string body) => Ensure(await messages.EditAsync(RequireAuthor(), id, body));

    private int RequireAuthor() =>
        Context.User?.AuthorId() ?? throw new HubException("sohbete yazmak için giriş yapmalısın");

    private static void Ensure(Result result)
    {
        if (!result.Succeeded) throw new HubException(result.Message);
    }
}
