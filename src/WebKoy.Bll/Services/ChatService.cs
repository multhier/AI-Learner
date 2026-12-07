using Microsoft.AspNetCore.Identity;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Repositories;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Core.Exceptions;
using WebKoy.Model.Entities;

namespace WebKoy.Bll.Services;

public class ChatService(IAppUnitOfWork uow, UserManager<AppUser> users) : IChatService
{
    public const int MaxLength = 2000;
    public const int HistorySize = 200;

    public async Task<ChatThreadDto> GetThreadForUserAsync(string userId)
    {
        var user = await users.FindByIdAsync(userId) ?? throw new NotFoundException("Kullanıcı bulunamadı.");
        var conv = await uow.ChatConversations.GetByUserAsync(userId);
        if (conv is null) return new ChatThreadDto(null, userId, user.UserName!, []);
        if (conv.UnreadByUser > 0)
        {
            conv.UnreadByUser = 0;
            await uow.SaveChangesAsync();
        }
        return new ChatThreadDto(conv.Id, userId, user.UserName!, await uow.ChatMessages.GetHistoryAsync(conv.Id, HistorySize));
    }

    public async Task<ChatThreadDto> GetThreadForStaffAsync(int conversationId)
    {
        var conv = await uow.ChatConversations.FindAsync(conversationId) ?? throw new NotFoundException("Konuşma bulunamadı.");
        var user = await users.FindByIdAsync(conv.UserId);
        if (conv.UnreadByStaff > 0)
        {
            conv.UnreadByStaff = 0;
            await uow.SaveChangesAsync();
        }
        return new ChatThreadDto(conv.Id, conv.UserId, user?.UserName ?? "?", await uow.ChatMessages.GetHistoryAsync(conv.Id, HistorySize));
    }

    public async Task<ChatMessageDto> SendFromUserAsync(string userId, string? body)
    {
        var text = Validate(body);
        var conv = await uow.ChatConversations.GetByUserAsync(userId);
        if (conv is null)
        {
            conv = new ChatConversation { UserId = userId };
            await uow.ChatConversations.AddAsync(conv);
        }
        conv.UnreadByStaff++;
        return await AddMessageAsync(conv, userId, fromStaff: false, text);
    }

    public async Task<ChatMessageDto> SendFromStaffAsync(string staffId, int conversationId, string? body)
    {
        var text = Validate(body);
        var conv = await uow.ChatConversations.FindAsync(conversationId) ?? throw new NotFoundException("Konuşma bulunamadı.");
        conv.UnreadByUser++;
        conv.UnreadByStaff = 0; // yanıtlayan yönetici konuşmayı okumuş sayılır
        return await AddMessageAsync(conv, staffId, fromStaff: true, text);
    }

    public async Task<ChatMessageDto> EditAsync(string editorId, int messageId, string? body)
    {
        var text = Validate(body);
        var msg = await uow.ChatMessages.GetWithSenderAsync(messageId) ?? throw new NotFoundException("Mesaj bulunamadı.");
        if (msg.SenderId != editorId) throw new BusinessException("Yalnızca kendi mesajınızı düzenleyebilirsiniz.", "forbidden");
        if (msg.Body != text)
        {
            msg.Body = text;
            msg.EditedAt = DateTime.UtcNow;
            await uow.SaveChangesAsync();
        }
        return ToDto(msg);
    }

    public Task<IReadOnlyList<ConversationSummaryDto>> ListConversationsAsync() => uow.ChatConversations.ListSummariesAsync(100);

    public async Task<string> GetConversationOwnerAsync(int conversationId) =>
        (await uow.ChatConversations.FindAsync(conversationId) ?? throw new NotFoundException("Konuşma bulunamadı.")).UserId;

    public Task<int> CountUnreadForStaffAsync() => uow.ChatConversations.CountUnreadByStaffAsync();

    private async Task<ChatMessageDto> AddMessageAsync(ChatConversation conv, string senderId, bool fromStaff, string text)
    {
        var msg = new ChatMessage { Conversation = conv, SenderId = senderId, FromStaff = fromStaff, Body = text };
        conv.LastMessageAt = msg.CreatedAt;
        await uow.ChatMessages.AddAsync(msg);
        await uow.SaveChangesAsync();
        return ToDto(await uow.ChatMessages.GetWithSenderAsync(msg.Id) ?? msg);
    }

    private static string Validate(string? body)
    {
        var text = (body ?? "").Trim();
        if (text.Length == 0) throw new BusinessException("Mesaj boş olamaz.");
        if (text.Length > MaxLength) throw new BusinessException($"Mesaj en fazla {MaxLength} karakter olabilir.");
        return text;
    }

    private static ChatMessageDto ToDto(ChatMessage m) =>
        new(m.Id, m.ConversationId, m.SenderId, m.Sender?.UserName ?? "", m.FromStaff, m.Body, m.CreatedAt, m.EditedAt);
}
