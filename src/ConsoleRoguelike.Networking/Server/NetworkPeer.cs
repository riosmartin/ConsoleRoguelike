using ConsoleRoguelike.Networking.Connections;

namespace ConsoleRoguelike.Networking.Server;

/// <summary>
/// A client that joined the server, as a player.
/// </summary>
public class NetworkPeer
{
    public int PlayerId { get; }
    public string PlayerName { get; }
    public string RemoteAddress => Connection.RemoteAddress;
    public Connection Connection { get; }

    public NetworkPeer(int playerId, string playerName, Connection connection)
    {
        PlayerId = playerId;
        PlayerName = playerName ?? throw new ArgumentNullException(nameof(playerName));
        Connection = connection ?? throw new ArgumentNullException(nameof(connection));
    }

    /// <summary>
    /// Queues a message without waiting for it to be written.
    /// </summary>
    public bool Send(object message)
    {
        return Connection.Send(message);
    }

    public Task<bool> SendAsync(object message)
    {
        return Connection.SendAsync(message);
    }

    public Task DisconnectAsync(string reason)
    {
        return Connection.CloseAsync(reason);
    }
}
