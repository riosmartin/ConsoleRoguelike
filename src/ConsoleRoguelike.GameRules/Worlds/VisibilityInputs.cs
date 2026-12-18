using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Worlds;

/// <summary>
/// Everything what some characters see is computed from: the map, its tiles, where each of them is and how far it sees, what
/// blocks vision, and the visibility the map had. While none of it changes, computing it again would give the same tiles.
/// </summary>
internal record VisibilityInputs(TileMap Map, int TerrainVersion, int VisibilityVersion, List<(Point Position, int Range)> Viewers, List<Point> Blockers)
{
    public int LightingVersion { get; init; }
    public static VisibilityInputs Of(TileMap map, IEnumerable<Character> viewers)
    {
        List<(Point, int)> positions = viewers.Select(x => (map.GetInhabitantPosition(x), x.VisionRange)).ToList();
        List<Point> blockers = map.Inhabitants.Values.Where(x => x.Object.BlocksVision).Select(x => x.Position).ToList();
        return new VisibilityInputs(map, map.TerrainVersion, map.VisibilityVersion, positions, blockers);
    }

    public bool Matches(VisibilityInputs other)
    {
        return other is not null
               && Map == other.Map
               && TerrainVersion == other.TerrainVersion
               && VisibilityVersion == other.VisibilityVersion
               && LightingVersion == other.LightingVersion
               && Viewers.SequenceEqual(other.Viewers)
               && Blockers.SequenceEqual(other.Blockers);
    }
}
