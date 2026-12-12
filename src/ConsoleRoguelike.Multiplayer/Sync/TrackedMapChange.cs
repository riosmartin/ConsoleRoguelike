using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Multiplayer.Sync;

/// <summary>
/// What changed in a map since it was last sent, by Guid.
/// </summary>
public record TrackedMapChange(Guid MapId, List<InhabitantPlacementState> Placed, List<Guid> Removed, List<ItemPileState> Piles, List<Point> RemovedPiles, byte[] Tiles)
{
    public bool IsEmpty => !Placed.Any() && !Removed.Any() && !Piles.Any() && !RemovedPiles.Any() && Tiles is null;
}
