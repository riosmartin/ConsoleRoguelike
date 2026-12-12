namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// What changed in a map: inhabitants placed or moved, inhabitants removed, piles changed or removed, and its tiles if any changed.
/// </summary>
public record MapChange(int Map, List<PlacementChange> Placed, List<int> Removed, List<ItemPileChange> Piles, List<Point> RemovedPiles, byte[] Tiles);
