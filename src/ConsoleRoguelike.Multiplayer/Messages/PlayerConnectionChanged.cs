namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// A player of the game left or came back. Its character passes its turns while it is away.
/// </summary>
public record PlayerConnectionChanged(int PlayerId, bool Connected);
