using Microsoft.AspNetCore.SignalR;
using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Dal.Identity;
using NvhRealty.Web.Infrastructure;

namespace NvhRealty.Web.Hubs;

/// <summary>
/// Sağ alttaki canlı destek panelinin gerçek zamanlı kanalı.
/// Gruplar: "conv-{id}" (o sohbetin ziyaretçi bağlantıları) ve "staff" (tüm yöneticiler).
/// İş kuralları (kim neyi düzenleyebilir) IChatService'te; hub yalnızca iletir.
/// </summary>
public sealed class ChatHub : Hub
{
    public const string Path = "/hubs/chat";
    private const string StaffGroup = "staff";
    private readonly IChatService _chat;

    public ChatHub(IChatService chat) => _chat = chat;

    private static string ConversationGroup(int id) => $"conv-{id}";
    private bool IsStaff => Context.User?.IsInRole(Roles.Admin) == true;
    private string? VisitorKey => ChatVisitorCookieMiddleware.GetKey(Context.GetHttpContext());

    private string? DisplayName =>
        Context.User?.Identity?.IsAuthenticated == true ? Context.User.Identity!.Name : null;

    // ---------- Ziyaretçi ----------

    /// <summary>Sayfa açılınca: ziyaretçinin açık sohbeti varsa geri döndürür.</summary>
    public async Task<ChatConversationDto?> Resume()
    {
        var key = VisitorKey ?? throw new HubException("Sohbet çerezi bulunamadı. Sayfayı yenileyin.");
        var dto = await _chat.GetForVisitorAsync(key, Context.ConnectionAborted);
        if (dto is not null) await Groups.AddToGroupAsync(Context.ConnectionId, ConversationGroup(dto.Id));
        return dto;
    }

    public async Task<ChatConversationDto> Start(string? name)
    {
        var key = VisitorKey ?? throw new HubException("Sohbet çerezi bulunamadı. Sayfayı yenileyin.");
        var dto = await _chat.StartOrResumeAsync(key, string.IsNullOrWhiteSpace(name) ? DisplayName ?? "Ziyaretçi" : name,
            Context.UserIdentifier, Context.ConnectionAborted);
        await Groups.AddToGroupAsync(Context.ConnectionId, ConversationGroup(dto.Id));
        await NotifyStaffListAsync();
        return dto;
    }

    // ---------- Ortak: gönder / düzenle / sil ----------

    public async Task<ChatMessageDto> Send(int conversationId, string body)
    {
        var actor = await ResolveActorAsync(conversationId);
        var result = await _chat.SendAsync(conversationId, actor, body, Context.ConnectionAborted);
        if (!result.Succeeded) throw new HubException(string.Join(" ", result.Errors));
        await BroadcastAsync("MessageReceived", result.Value!);
        await NotifyStaffListAsync();
        return result.Value!;
    }

    public async Task<ChatMessageDto> Edit(int messageId, string body)
    {
        var result = await _chat.EditAsync(messageId, await CurrentActorAsync(), body, Context.ConnectionAborted);
        if (!result.Succeeded) throw new HubException(string.Join(" ", result.Errors));
        await BroadcastAsync("MessageUpdated", result.Value!);
        return result.Value!;
    }

    public async Task<ChatMessageDto> Delete(int messageId)
    {
        var result = await _chat.DeleteAsync(messageId, await CurrentActorAsync(), Context.ConnectionAborted);
        if (!result.Succeeded) throw new HubException(string.Join(" ", result.Errors));
        await BroadcastAsync("MessageUpdated", result.Value!);
        await NotifyStaffListAsync();
        return result.Value!;
    }

    /// <summary>"Yazıyor..." göstergesi.</summary>
    public async Task Typing(int conversationId)
    {
        if (IsStaff)
            await Clients.Group(ConversationGroup(conversationId)).SendAsync("Typing", conversationId, "Danışman");
        else if (VisitorKey is { } key && await _chat.VisitorOwnsAsync(conversationId, key, Context.ConnectionAborted))
            await Clients.Group(StaffGroup).SendAsync("Typing", conversationId, "Ziyaretçi");
    }

    // ---------- Yönetici ----------

    public async Task<IReadOnlyList<ChatConversationSummary>> JoinStaff()
    {
        EnsureStaff();
        await Groups.AddToGroupAsync(Context.ConnectionId, StaffGroup);
        return await _chat.GetRecentAsync(50, Context.ConnectionAborted);
    }

    public async Task<ChatConversationDto> OpenConversation(int conversationId)
    {
        EnsureStaff();
        var dto = await _chat.GetForStaffAsync(conversationId, Context.UserIdentifier!, Context.ConnectionAborted)
                  ?? throw new HubException("Sohbet bulunamadı.");
        await _chat.MarkReadByStaffAsync(conversationId, Context.ConnectionAborted);
        await NotifyStaffListAsync();
        return dto;
    }

    public async Task Close(int conversationId)
    {
        EnsureStaff();
        var result = await _chat.CloseAsync(conversationId, Context.ConnectionAborted);
        if (!result.Succeeded) throw new HubException(string.Join(" ", result.Errors));
        await Clients.Group(ConversationGroup(conversationId)).SendAsync("ConversationClosed", conversationId);
        await NotifyStaffListAsync();
    }

    // ---------- Yardımcılar ----------

    private void EnsureStaff()
    {
        if (!IsStaff) throw new HubException("Bu işlem için yönetici yetkisi gerekir.");
    }

    private async Task<ChatActor> ResolveActorAsync(int conversationId)
    {
        if (IsStaff) return StaffActor();
        var key = VisitorKey;
        if (key is null || !await _chat.VisitorOwnsAsync(conversationId, key, Context.ConnectionAborted))
            throw new HubException("Bu sohbete erişim izniniz yok.");
        return VisitorActor(key);
    }

    private Task<ChatActor> CurrentActorAsync() =>
        Task.FromResult(IsStaff ? StaffActor() : VisitorActor(VisitorKey ?? throw new HubException("Sohbet çerezi bulunamadı.")));

    private ChatActor StaffActor() => ChatActor.Staff(Context.UserIdentifier!, "Danışman");
    private ChatActor VisitorActor(string key) => ChatActor.Visitor(key, DisplayName ?? "Ziyaretçi");

    /// <summary>Ziyaretçiye danışman kimliği gizlenmiş kopya, yöneticilere tam kopya gider.</summary>
    private async Task BroadcastAsync(string method, ChatMessageDto message)
    {
        await Clients.Group(ConversationGroup(message.ConversationId)).SendAsync(method, message.ForVisitor());
        await Clients.Group(StaffGroup).SendAsync(method, message);
    }

    private async Task NotifyStaffListAsync() =>
        await Clients.Group(StaffGroup).SendAsync("ConversationsChanged", await _chat.GetRecentAsync(50, Context.ConnectionAborted));
}
