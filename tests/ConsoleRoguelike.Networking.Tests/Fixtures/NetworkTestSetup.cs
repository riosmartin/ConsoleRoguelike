namespace ConsoleRoguelike.Networking.Tests.Fixtures;

/// <summary>
/// Serializers and settings for the tests: a fast heartbeat, and timeouts short enough for tests but long enough for slow machines.
/// </summary>
public static class NetworkTestSetup
{
    public const int ProtocolVersion = 3;
    public const string BuildFingerprint = "build-1";

    public static readonly ConnectionSettings Connection = new ConnectionSettings
    {
        HeartbeatInterval = TimeSpan.FromMilliseconds(50),
        Timeout = TimeSpan.FromSeconds(2),
        MaxMessageSize = 64 * 1024,
    };

    public static readonly ServerSettings Server = new ServerSettings(ProtocolVersion, BuildFingerprint)
    {
        HandshakeTimeout = TimeSpan.FromMilliseconds(500),
        Connection = Connection,
    };

    public static MessageTypes Types()
    {
        return new MessageTypes().Register<Chat>();
    }

    public static JsonMessageSerializer Serializer()
    {
        return new JsonMessageSerializer(Types());
    }

    public static Hello Hello(string playerName = "Ana")
    {
        return new Hello(ProtocolVersion, BuildFingerprint, playerName);
    }
}
