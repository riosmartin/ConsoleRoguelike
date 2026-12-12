namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// An inhabitant placed on a map or moved within it.
/// </summary>
public record PlacementChange(int Entity, Point Position);
