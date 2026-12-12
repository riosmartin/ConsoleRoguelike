using ConsoleRoguelike.Networking.Connections;

namespace ConsoleRoguelike.Networking.Server;

/// <summary>
/// What a client must match to join (protocol version and build), how long it has to say <see cref="Messages.Hello"/>,
/// the longest player name, how many clients can be joining at once (in total and from one address: waiting for approval counts),
/// and the settings of each connection.
/// </summary>
public record ServerSettings(int ProtocolVersion, string BuildFingerprint)
{
    public TimeSpan HandshakeTimeout { get; init; } = TimeSpan.FromSeconds(10);
    public int MaxPlayerNameLength { get; init; } = 24;
    public int MaxPendingConnections { get; init; } = 32;
    public int MaxPendingConnectionsPerAddress { get; init; } = 4;
    public ConnectionSettings Connection { get; init; } = new ConnectionSettings();
}
