using System.Collections.Concurrent;

namespace InstagramClone.Services;

public class ChatConnectionManager
{
    private readonly ConcurrentDictionary<string, HashSet<string>> _connections = new();
    private readonly object _lock = new();

    public void AddConnection(string userId, string connectionId)
    {
        lock (_lock)
        {
            var connections = _connections.GetOrAdd(userId, _ => []);
            connections.Add(connectionId);
        }
    }

    public void RemoveConnection(string userId, string connectionId)
    {
        lock (_lock)
        {
            if (!_connections.TryGetValue(userId, out var connections))
                return;

            connections.Remove(connectionId);
            if (connections.Count == 0)
                _connections.TryRemove(userId, out _);
        }
    }

    public IReadOnlyList<string> GetConnections(string userId)
    {
        lock (_lock)
        {
            return _connections.TryGetValue(userId, out var connections)
                ? connections.ToList()
                : [];
        }
    }

    public bool IsOnline(string userId) => GetConnections(userId).Count > 0;
}
