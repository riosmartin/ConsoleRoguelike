using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Multiplayer.Sync;

/// <summary>
/// What changed in a map since it was last sent, by Guid.
/// </summary>
public record TrackedMapChange(Guid MapId, List<InhabitantPlacementState> Placed, List<Guid> Removed, List<ItemPileState> Piles, List<Point> RemovedPiles, byte[] Tiles)
{
    /// <summary>
    /// The tiles explored since it was last sent, when clients can't compute them. Null otherwise, as <see cref="Visible"/>.
    /// </summary>
    public List<GameRules.Maps.DepletedResource> DepletedResources { get; init; }
    public List<Point> Explored { get; init; }
    public List<Point> Visible { get; init; }

    public bool IsEmpty => !Placed.Any() && !Removed.Any() && !Piles.Any() && !RemovedPiles.Any() && Tiles is null && Explored is null && DepletedResources is null;
}
