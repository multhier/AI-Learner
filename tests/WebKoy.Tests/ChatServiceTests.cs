using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Core.Exceptions;
using WebKoy.Model.Entities;

namespace WebKoy.Tests;

/// <summary>Destek sohbeti iş kuralları (gerçek DI kapsayıcısı + InMemory veritabanı).</summary>
public sealed class ChatServiceTests(ApiTests.Factory f) : IClassFixture<ApiTests.Factory>
{
    private async Task<(IServiceScope Scope, IChatService Chat, AppUser User, AppUser Staff)> SetupAsync()
    {
        var scope = f.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var id = Guid.NewGuid().ToString("N")[..8];
        var user = new AppUser { UserName = "u" + id, Email = $"u{id}@ex.com" };
        var staff = new AppUser { UserName = "s" + id, Email = $"s{id}@ex.com" };
        await users.CreateAsync(user, "Sifre12345");
        await users.CreateAsync(staff, "Sifre12345");
        return (scope, scope.ServiceProvider.GetRequiredService<IChatService>(), user, staff);
    }

    [Fact]
    public async Task User_message_creates_conversation_and_staff_reply_is_in_same_thread()
    {
        var (scope, chat, user, staff) = await SetupAsync();
        using var _ = scope;

        var m1 = await chat.SendFromUserAsync(user.Id, "  Yardım lütfen  ");
        Assert.Equal("Yardım lütfen", m1.Body);
        Assert.False(m1.FromStaff);
        Assert.True(await chat.CountUnreadForStaffAsync() >= 1);

        var m2 = await chat.SendFromStaffAsync(staff.Id, m1.ConversationId, "Buradayız");
        Assert.True(m2.FromStaff);
        Assert.Equal(m1.ConversationId, m2.ConversationId);

        var thread = await chat.GetThreadForUserAsync(user.Id);
        Assert.Equal(["Yardım lütfen", "Buradayız"], thread.Messages.Select(m => m.Body).ToArray());
        Assert.Equal(user.Id, await chat.GetConversationOwnerAsync(m1.ConversationId));
    }

    [Fact]
    public async Task Only_the_author_can_edit_a_message_and_edit_is_marked()
    {
        var (scope, chat, user, staff) = await SetupAsync();
        using var _ = scope;
        var msg = await chat.SendFromUserAsync(user.Id, "ilk hali");

        var ex = await Assert.ThrowsAsync<BusinessException>(() => chat.EditAsync(staff.Id, msg.Id, "başkası"));
        Assert.Equal("forbidden", ex.ErrorType);

        var edited = await chat.EditAsync(user.Id, msg.Id, "düzeltilmiş hali");
        Assert.Equal("düzeltilmiş hali", edited.Body);
        Assert.NotNull(edited.EditedAt);
        Assert.Equal(user.UserName, edited.SenderName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Empty_message_is_rejected(string body)
    {
        var (scope, chat, user, _) = await SetupAsync();
        using var __ = scope;
        await Assert.ThrowsAsync<BusinessException>(() => chat.SendFromUserAsync(user.Id, body));
    }

    [Fact]
    public async Task Too_long_message_is_rejected()
    {
        var (scope, chat, user, _) = await SetupAsync();
        using var __ = scope;
        await Assert.ThrowsAsync<BusinessException>(() => chat.SendFromUserAsync(user.Id, new string('a', 2001)));
    }
}
