namespace ConsoleRoguelike.Networking.Messages;

/// <summary>
/// The client joined, as the given player.
/// </summary>
public record Welcome(int PlayerId);
