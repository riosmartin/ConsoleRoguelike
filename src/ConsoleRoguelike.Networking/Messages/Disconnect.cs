namespace ConsoleRoguelike.Networking.Messages;

/// <summary>
/// The sender is closing the connection, and why.
/// </summary>
public record Disconnect(string Reason);
