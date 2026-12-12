using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// A captured map. <see cref="Tiles"/> and <see cref="Visibility"/> have one byte per tile, row by row (index = y * width + x).
/// </summary>
public record MapState(Guid Id,
                       int Width,
                       int Height,
                       byte[] Tiles,
                       byte[] Visibility,
                       List<Point> VisibleTiles,
                       List<InhabitantPlacementState> Inhabitants,
                       List<ItemPileState> ItemPiles,
                       List<TransitionState> Transitions,
                       Dictionary<MapBorder, Guid> BorderingMaps);
