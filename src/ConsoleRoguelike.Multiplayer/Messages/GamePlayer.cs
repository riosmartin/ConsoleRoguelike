namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// A player of the game being played: its player id, its character, its name and whether it is connected.
/// </summary>
public record GamePlayer(int PlayerId, Guid CharacterId, string Name, bool Connected);
