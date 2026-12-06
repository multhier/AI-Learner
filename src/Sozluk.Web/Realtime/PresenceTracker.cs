using System.Collections.Concurrent;

namespace Sozluk.Web.Realtime;

/// <summary>Sohbet paneline bağlı (çevrimiçi) yazarları takip eder.</summary>
public interface IPresenceTracker
{
    void Connected(string connectionId, string nick);
    void Disconnected(string connectionId);
    IReadOnlyList<string> OnlineNicks();
}

public sealed class PresenceTracker : IPresenceTracker
{
    private readonly ConcurrentDictionary<string, string> _connections = new();

    public void Connected(string connectionId, string nick) => _connections[connectionId] = nick;

    public void Disconnected(string connectionId) => _connections.TryRemove(connectionId, out _);

    public IReadOnlyList<string> OnlineNicks() =>
        _connections.Values.Distinct().OrderBy(n => n, StringComparer.Create(new("tr-TR"), true)).ToList();
}
