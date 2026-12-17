namespace ConsoleRoguelike.Networking.Connections;

/// <summary>
/// How often a connection sends a <see cref="Messages.Ping"/>, how long the other side can stay silent before the connection
/// counts as lost, and the largest message it sends or accepts. A server can also limit what its clients send: smaller messages,
/// and not too many of them. Breaking a limit is a protocol error, which closes the connection. How much can wait to be sent is
/// limited too.
/// </summary>
public record ConnectionSettings
{
    public const int DefaultMaxMessageSize = 16 * 1024 * 1024;
    public const int DefaultMaxOutgoingQueueSize = 4 * 1024 * 1024;

    public TimeSpan HeartbeatInterval { get; init; } = TimeSpan.FromSeconds(2);
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(10);
    public int MaxMessageSize { get; init; } = DefaultMaxMessageSize;

    /// <summary>
    /// How many bytes can wait to be written before the connection is closed, as the other side fell too far behind.
    /// </summary>
    public int MaxOutgoingQueueSize { get; init; } = DefaultMaxOutgoingQueueSize;

    /// <summary>
    /// The largest message accepted from the other side, when lower than <see cref="MaxMessageSize"/>. Null for no other limit.
    /// </summary>
    public int? MaxReceivedMessageSize { get; init; }

    /// <summary>
    /// How many messages a second the other side can send, on average. It can send twice as many at once after a quiet moment.
    /// Null for no limit.
    /// </summary>
    public int? MaxReceivedMessagesPerSecond { get; init; }
}
