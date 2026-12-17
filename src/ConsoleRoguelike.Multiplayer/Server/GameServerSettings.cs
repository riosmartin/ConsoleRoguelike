using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Networking.Server;

namespace ConsoleRoguelike.Multiplayer.Server;

/// <summary>
/// Which game versions can join, how many players fit, whether the game ends when its host leaves, how time passes, and the
/// networking settings.
/// By default each client's messages are limited to 64 KiB and 50 a second: clients only send small messages now and then.
/// </summary>
public record GameServerSettings(string BuildFingerprint)
{
    /// <summary>
    /// How often continuous time ticks at each speed, from the fastest (<see cref="GameSpeed"/>), unless the settings say otherwise.
    /// Nothing else may assume how long a tick is.
    /// </summary>
    public static readonly IReadOnlyList<TimeSpan> DefaultTickIntervals = new[] { TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(250), TimeSpan.FromMilliseconds(500) };

    public IReadOnlyList<TimeSpan> TickIntervals { get; init; } = DefaultTickIntervals;

    /// <summary>
    /// The least time between two updates the clients verify: the others carry no hash, which saves hashing on both sides. Updates
    /// that change the map, and every update in turn-based time, are always verified. Zero verifies every update.
    /// </summary>
    public TimeSpan VerificationInterval { get; init; } = TimeSpan.FromMilliseconds(500);

    /// <summary>
    /// How time passes when a new game starts. A saved game keeps its own.
    /// </summary>
    public TimeMode StartingTimeMode { get; init; } = TimeMode.Continuous;

    public int ProtocolVersion { get; init; } = GameProtocol.Version;
    public bool AllowDifferentVersions { get; init; }
    public int MaxPlayers { get; init; } = 8;
    public TimeSpan HandshakeTimeout { get; init; } = TimeSpan.FromSeconds(10);
    public ConnectionSettings Connection { get; init; } = new ConnectionSettings
    {
        MaxReceivedMessageSize = 64 * 1024,
        MaxReceivedMessagesPerSecond = 50,
    };

    /// <summary>
    /// True when the server runs in the host's game, which can't go on without it. A dedicated server sets it to false: the host
    /// only leads the lobby, and when it leaves another player does.
    /// </summary>
    public bool EndsWhenHostLeaves { get; init; } = true;

    public ServerSettings ToServerSettings()
    {
        return new ServerSettings(ProtocolVersion, BuildFingerprint)
        {
            AllowDifferentVersions = AllowDifferentVersions,
            HandshakeTimeout = HandshakeTimeout,
            Connection = Connection,
        };
    }
}
