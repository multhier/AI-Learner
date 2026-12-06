using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using NvhRealty.Bll.Models;

namespace NvhRealty.Tests;

/// <summary>SignalR uçtan uca: gerçek ChatHub'a test sunucusu üzerinden bağlanılır.</summary>
public class ChatHubTests : IClassFixture<AppFactory>
{
    private readonly AppFactory _factory;
    public ChatHubTests(AppFactory factory) => _factory = factory;

    private HubConnection Connect(string visitorKey)
    {
        _ = _factory.Server; // sunucuyu başlat
        return new HubConnectionBuilder()
            .WithUrl(new Uri(_factory.Server.BaseAddress, "/hubs/chat"), o =>
            {
                o.Transports = HttpTransportType.LongPolling;
                o.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
                o.Headers["Cookie"] = "chat_visitor=" + visitorKey;
            })
            .Build();
    }

    [Fact]
    public async Task Visitor_sends_and_edits_message_live_but_other_visitor_cannot_edit()
    {
        var aliceKey = new string('a', 48);
        var malloryKey = new string('b', 48);
        await using var alice = Connect(aliceKey);
        await using var mallory = Connect(malloryKey);

        var updated = new TaskCompletionSource<ChatMessageDto>(TaskCreationOptions.RunContinuationsAsynchronously);
        alice.On<ChatMessageDto>("MessageUpdated", m => updated.TrySetResult(m));

        await alice.StartAsync();
        await mallory.StartAsync();

        var conv = await alice.InvokeAsync<ChatConversationDto>("Start", "Alice");
        var sent = await alice.InvokeAsync<ChatMessageDto>("Send", conv.Id, "Merhaba");
        Assert.Equal("Merhaba", sent.Body);

        // Başka bir ziyaretçi bu sohbete yazamaz ve mesajı düzenleyemez.
        await Assert.ThrowsAsync<HubException>(() => mallory.InvokeAsync<ChatMessageDto>("Send", conv.Id, "araya giriyorum"));
        await Assert.ThrowsAsync<HubException>(() => mallory.InvokeAsync<ChatMessageDto>("Edit", sent.Id, "hacked"));

        // Sahibi düzenleyebilir ve değişiklik anında yayınlanır.
        var edited = await alice.InvokeAsync<ChatMessageDto>("Edit", sent.Id, "Merhaba, 2+1 kiralık arıyorum");
        Assert.True(edited.IsEdited);
        var pushed = await updated.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.Equal("Merhaba, 2+1 kiralık arıyorum", pushed.Body);
        Assert.Null(pushed.StaffUserId);
    }

    [Fact]
    public async Task Staff_methods_require_admin()
    {
        await using var visitor = Connect(new string('c', 48));
        await visitor.StartAsync();
        await Assert.ThrowsAsync<HubException>(() => visitor.InvokeAsync<object>("JoinStaff"));
    }
}
