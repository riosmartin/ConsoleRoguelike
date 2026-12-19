namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// What changed in a map: inhabitants placed or moved, inhabitants removed, piles changed or removed, and its tiles if any changed.
/// Also what was explored and what is visible, when clients can't compute it (null otherwise).
/// </summary>
public record MapChange(int Map, List<PlacementChange> Placed, List<int> Removed, List<ItemPileChange> Piles, List<Point> RemovedPiles, byte[] Tiles, List<Point> Explored, List<Point> Visible)
{
    public List<GameRules.Maps.DepletedResource> DepletedResources { get; init; }
}
