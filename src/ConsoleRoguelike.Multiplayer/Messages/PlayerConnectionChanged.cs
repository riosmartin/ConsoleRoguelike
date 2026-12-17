namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// A player of the game left or came back. Its character passes its turns (in continuous time, does nothing on each tick) while it is away, as long as a player with a living character is connected.
/// </summary>
public record PlayerConnectionChanged(int PlayerId, bool Connected);
