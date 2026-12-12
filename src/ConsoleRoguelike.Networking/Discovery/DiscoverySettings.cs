namespace ConsoleRoguelike.Networking.Discovery;

/// <summary>
/// How games are found on the local network: the UDP port hosts listen on, how often a search is broadcast, and how long a game
/// that stopped answering stays in the list.
/// </summary>
public record DiscoverySettings
{
    public const int DefaultPort = 47701;

    public int Port { get; init; } = DefaultPort;
    public TimeSpan SearchInterval { get; init; } = TimeSpan.FromSeconds(2);
    public TimeSpan GameLifetime { get; init; } = TimeSpan.FromSeconds(6);

    /// <summary>
    /// Datagrams beyond this size aren't read: discovery messages are small.
    /// </summary>
    public int MaxDatagramSize { get; init; } = 4096;
}
