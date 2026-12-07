using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using WebKoy.Bll.Common;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Services.Interfaces;

namespace WebKoy.Web.Hubs;

/// <summary>
/// Sağ alttaki destek sohbeti. Her kullanıcı yönetim ekibiyle konuşur; yöneticiler "staff" grubundadır.
/// İstemci olayları: MessageReceived(dto), MessageEdited(dto).
/// </summary>
[Authorize]
public class ChatHub(IChatService chat) : Hub
{
    public const string StaffGroup = "staff";

    private string UserId => Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private bool IsStaff => Context.User!.IsInRole(Roles.Admin);

    public override async Task OnConnectedAsync()
    {
        if (IsStaff) await Groups.AddToGroupAsync(Context.ConnectionId, StaffGroup);
        await base.OnConnectedAsync();
    }

    /// <summary>Kullanıcının kendi konuşma geçmişi (panel açılınca).</summary>
    public Task<ChatThreadDto> LoadMine() => HubErrors.Guard(() => chat.GetThreadForUserAsync(UserId));

    public Task<ChatMessageDto> Send(string body) => HubErrors.Guard(async () =>
    {
        var msg = await chat.SendFromUserAsync(UserId, body);
        await Broadcast("MessageReceived", msg, UserId);
        return msg;
    });

    /// <summary>Mesajını sonradan düzenleme: herkesin ekranında anında güncellenir.</summary>
    public Task<ChatMessageDto> Edit(int messageId, string body) => HubErrors.Guard(async () =>
    {
        var msg = await chat.EditAsync(UserId, messageId, body);
        await Broadcast("MessageEdited", msg, await chat.GetConversationOwnerAsync(msg.ConversationId));
        return msg;
    });

    [Authorize(Roles = Roles.Admin)]
    public Task<ChatThreadDto> LoadConversation(int conversationId) =>
        HubErrors.Guard(() => chat.GetThreadForStaffAsync(conversationId));

    [Authorize(Roles = Roles.Admin)]
    public Task<ChatMessageDto> StaffSend(int conversationId, string body) => HubErrors.Guard(async () =>
    {
        var msg = await chat.SendFromStaffAsync(UserId, conversationId, body);
        await Broadcast("MessageReceived", msg, await chat.GetConversationOwnerAsync(conversationId));
        return msg;
    });

    /// <summary>Mesajı konuşmanın sahibine (tüm sekmelerine) ve tüm yöneticilere iletir.</summary>
    private Task Broadcast(string method, ChatMessageDto msg, string conversationOwnerId) =>
        Task.WhenAll(
            Clients.User(conversationOwnerId).SendAsync(method, msg),
            Clients.Group(StaffGroup).SendAsync(method, msg));
}
