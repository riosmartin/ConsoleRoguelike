namespace ConsoleRoguelike.Networking.Messages;

/// <summary>
/// The first message of a client: the protocol and build it runs, and the name of its player.
/// </summary>
public record Hello(int ProtocolVersion, string BuildFingerprint, string PlayerName);
