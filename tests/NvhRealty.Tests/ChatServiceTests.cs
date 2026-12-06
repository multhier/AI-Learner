using Microsoft.EntityFrameworkCore;
using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services;
using NvhRealty.Core.Abstractions;
using NvhRealty.Dal.Context;
using NvhRealty.Dal.Interceptors;
using NvhRealty.Dal.UnitOfWork;

namespace NvhRealty.Tests;

/// <summary>
/// Canlı destekteki "kullanıcı kendi mesajını düzenleyebilir" kuralının testleri.
/// Gerçek UnitOfWork + InMemory veritabanı kullanılır.
/// </summary>
public class ChatServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly ChatService _chat;

    public ChatServiceTests()
    {
        var clock = new SystemDateTimeProvider();
        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("chat-" + Guid.NewGuid())
            .AddInterceptors(new TimestampInterceptor(clock)).Options);
        _chat = new ChatService(new UnitOfWork(_db), clock);
    }

    public void Dispose() => _db.Dispose();

    private static readonly ChatActor Alice = ChatActor.Visitor("visitor-alice-0000000000000000000000", "Alice");
    private static readonly ChatActor Mallory = ChatActor.Visitor("visitor-mallory-00000000000000000000", "Mallory");
    private static readonly ChatActor Staff1 = ChatActor.Staff("staff-1", "Danışman");
    private static readonly ChatActor Staff2 = ChatActor.Staff("staff-2", "Danışman");

    private async Task<(int conversationId, int messageId)> AliceSaysHello()
    {
        var conv = await _chat.StartOrResumeAsync(Alice.Key, "Alice", null);
        var sent = await _chat.SendAsync(conv.Id, Alice, "Merhaba");
        Assert.True(sent.Succeeded);
        return (conv.Id, sent.Value!.Id);
    }

    [Fact]
    public async Task Visitor_can_edit_own_message()
    {
        var (_, id) = await AliceSaysHello();
        var edited = await _chat.EditAsync(id, Alice, "Merhaba, kiralık daire arıyorum");

        Assert.True(edited.Succeeded);
        Assert.Equal("Merhaba, kiralık daire arıyorum", edited.Value!.Body);
        Assert.True(edited.Value.IsEdited);
    }

    [Fact]
    public async Task Visitor_cannot_edit_someone_elses_message()
    {
        var (_, id) = await AliceSaysHello();
        var result = await _chat.EditAsync(id, Mallory, "hacked");

        Assert.False(result.Succeeded);
        Assert.Equal("Merhaba", (await _db.ChatMessages.FindAsync(id))!.Body);
    }

    [Fact]
    public async Task Staff_can_edit_only_own_messages()
    {
        var (convId, visitorMsg) = await AliceSaysHello();
        var reply = await _chat.SendAsync(convId, Staff1, "Hoş geldiniz");

        Assert.False((await _chat.EditAsync(visitorMsg, Staff1, "değişti")).Succeeded);
        Assert.False((await _chat.EditAsync(reply.Value!.Id, Staff2, "değişti")).Succeeded);
        Assert.True((await _chat.EditAsync(reply.Value.Id, Staff1, "Hoş geldiniz! Size nasıl yardımcı olabilirim?")).Succeeded);
    }

    [Fact]
    public async Task Deleted_message_is_hidden_and_cannot_be_edited()
    {
        var (_, id) = await AliceSaysHello();
        var deleted = await _chat.DeleteAsync(id, Alice);

        Assert.True(deleted.Succeeded);
        Assert.True(deleted.Value!.IsDeleted);
        Assert.False((await _chat.EditAsync(id, Alice, "geri al")).Succeeded);
    }

    [Fact]
    public async Task Empty_or_too_long_message_is_rejected()
    {
        var conv = await _chat.StartOrResumeAsync(Alice.Key, "Alice", null);
        Assert.False((await _chat.SendAsync(conv.Id, Alice, "   ")).Succeeded);
        Assert.False((await _chat.SendAsync(conv.Id, Alice, new string('x', 1001))).Succeeded);
    }

    [Fact]
    public async Task Visitor_message_increments_unread_and_staff_reply_resets_it()
    {
        var (convId, _) = await AliceSaysHello();
        await _chat.SendAsync(convId, Alice, "Orada mısınız?");
        Assert.Equal(2, (await _chat.GetRecentAsync()).Single().UnreadByStaff);

        await _chat.SendAsync(convId, Staff1, "Buradayım");
        Assert.Equal(0, (await _chat.GetRecentAsync()).Single().UnreadByStaff);
    }

    [Fact]
    public async Task Visitor_owns_only_own_conversation_and_staff_id_is_hidden_from_visitor()
    {
        var (convId, _) = await AliceSaysHello();
        await _chat.SendAsync(convId, Staff1, "Merhaba");

        Assert.True(await _chat.VisitorOwnsAsync(convId, Alice.Key));
        Assert.False(await _chat.VisitorOwnsAsync(convId, Mallory.Key));

        var forVisitor = await _chat.GetForVisitorAsync(Alice.Key);
        Assert.All(forVisitor!.Messages, m => Assert.Null(m.StaffUserId));
        var forStaff = await _chat.GetForStaffAsync(convId, "staff-1");
        Assert.Contains(forStaff!.Messages, m => m.StaffUserId == "staff-1");
    }

    [Fact]
    public async Task Timestamps_are_set_by_interceptor()
    {
        var (_, id) = await AliceSaysHello();
        var msg = await _db.ChatMessages.FindAsync(id);
        Assert.NotEqual(default, msg!.CreatedAt);
        await _chat.EditAsync(id, Alice, "düzenlendi");
        Assert.NotNull((await _db.ChatMessages.FindAsync(id))!.UpdatedAt);
    }
}
