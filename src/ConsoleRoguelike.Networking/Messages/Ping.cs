namespace ConsoleRoguelike.Networking.Messages;

/// <summary>
/// Sent regularly by both sides, so each one knows the other is still there. It is answered with a <see cref="Pong"/>.
/// </summary>
public record Ping;
