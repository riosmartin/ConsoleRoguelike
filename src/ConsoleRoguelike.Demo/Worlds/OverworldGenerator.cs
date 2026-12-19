using ConsoleRoguelike.Demo.Worlds.MapGenerators;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Demo.Worlds;

/// <summary>
/// Surrounds a map with random forests in a 3x3 grid connected by the borders of its maps. The outside of the grid is closed.
/// Each forest has the entrance to its own cavern.
/// </summary>
public class OverworldGenerator
{
    public const int MapWidth = 128;
    public const int MapHeight = 64;
    private const int GridSize = 3;
    private const int CavernEntranceBorderDistance = 8;
    private static readonly Point _centerCell = new Point(1, 1);

    private readonly Random _random;
    private readonly List<TileMap> _forests = new List<TileMap>();
    private readonly List<TileMap> _caverns = new List<TileMap>();
    public IReadOnlyList<TileMap> Forests => _forests;
    public IReadOnlyList<TileMap> Caverns => _caverns;

    public OverworldGenerator(Random random)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public void Surround(TileMap centerMap)
    {
        if (centerMap.Width != MapWidth || centerMap.Height != MapHeight)
            throw new ArgumentException($"The map must be {MapWidth}x{MapHeight}");

        Dictionary<Point, TileMap> grid = new Dictionary<Point, TileMap>();
        foreach (Point cell in new Rectangle(0, 0, GridSize, GridSize).Positions())
        {
            grid.Add(cell, cell == _centerCell ? centerMap : GenerateForest(cell));
        }

        foreach (Point cell in grid.Keys)
        {
            //The other two borders are connected from the map at the other side.
            foreach (MapBorder border in GetConnectedBorders(cell).Where(x => x is MapBorder.East or MapBorder.South))
            {
                grid[cell].ConnectBorder(border, grid[cell + border.GetDirection()]);
            }
        }
    }

    private TileMap GenerateForest(Point cell)
    {
        TileMap forest = new ForestMapGenerator(MapWidth, MapHeight, _random, GetConnectedBorders(cell)).Generate();
        TileMap cavern = new CavernMapGenerator(MapWidth, MapHeight, _random).Generate();
        string direction = (cell.Y < 1 ? "north" : cell.Y > 1 ? "south" : "") + (cell.X < 1 ? "west" : cell.X > 1 ? "east" : "");
        forest.NameId = $"{direction}-forest";
        forest.HasDaylight = true;
        forest.IsWilderness = true;
        cavern.IsWilderness = true;
        cavern.NameId = $"{direction}-cavern";

        MapExit forestExit = new TransitionPlacer(forest, _random).PlaceRandomExit(CavernEntranceBorderDistance);
        MapExit cavernExit = new TransitionPlacer(cavern, _random).PlaceExit();
        forestExit.ConnectWith(cavernExit, Tile.CavernEntrance, Tile.ForestEntrance);

        _forests.Add(forest);
        _caverns.Add(cavern);

        return forest;
    }

    private static MapBorder[] GetConnectedBorders(Point cell)
    {
        return Enum.GetValues<MapBorder>().Where(x => IsInGrid(cell + x.GetDirection())).ToArray();
    }

    private static bool IsInGrid(Point cell)
    {
        return cell.X >= 0 && cell.Y >= 0 && cell.X < GridSize && cell.Y < GridSize;
    }
}
