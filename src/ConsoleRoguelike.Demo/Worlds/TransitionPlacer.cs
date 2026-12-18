using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Demo.Worlds;

/// <summary>
/// Chooses where to place the exits of a generated map. The player can't walk past a transition without taking it,
/// so exits are only placed where they don't cut the way between other tiles, and never on the borders of the map.
/// </summary>
public class TransitionPlacer
{
    private readonly TileMap _map;
    private readonly Random _random;
    private readonly List<MapExit> _exits = new List<MapExit>();

    public TransitionPlacer(TileMap map, Random random)
    {
        _map = map ?? throw new ArgumentNullException(nameof(map));
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    /// <summary>
    /// Places an exit as far as possible from the previous ones.
    /// </summary>
    public MapExit PlaceExit()
    {
        Dictionary<Point, int> distances = GetWalkingDistances(GetReferencePositions());
        List<Point> validPositions = distances.Keys.Where(x => IsValidPosition(x, 1)).ToList();

        return AddExit(validPositions.OrderByDescending(x => distances[x]).ToList());
    }

    /// <summary>
    /// Places an exit anywhere at the given distance or more from the borders of the map.
    /// </summary>
    public MapExit PlaceRandomExit(int minimumBorderDistance)
    {
        List<Point> validPositions = GetFreePositions().Where(x => IsValidPosition(x, Math.Max(1, minimumBorderDistance))).ToList();
        //A particularly open forest may have no suitable wall or tree near the middle. An open clearing is safe too.
        if (!validPositions.Any())
            validPositions = GetFreePositions().Where(x => IsValidPosition(x, Math.Max(1, minimumBorderDistance), true)).ToList();

        return AddExit(validPositions.OrderBy(x => _random.Next()).ToList());
    }

    private MapExit AddExit(List<Point> validPositions)
    {
        if (!validPositions.Any())
            throw new Exception("There isn't any valid position left to place an exit");

        Point position = validPositions.First();
        Point arrivalPosition = PointExtensions.OrthogonalDirections.Select(x => position + x).First(IsFree);
        MapExit exit = new MapExit(_map, position, arrivalPosition);
        _exits.Add(exit);

        return exit;
    }

    //The first exit is placed far from a random tile, which takes it to some end of the map.
    private List<Point> GetReferencePositions()
    {
        if (_exits.Any())
            return _exits.Select(x => x.ArrivalPosition).ToList();

        List<Point> freePositions = GetFreePositions();
        if (!freePositions.Any())
            throw new Exception("Tried to place an exit in a map without free tiles");

        return new List<Point> { freePositions[_random.Next(freePositions.Count)] };
    }

    private List<Point> GetFreePositions()
    {
        return new Rectangle(0, 0, _map.Width, _map.Height).Positions().Where(IsFree).ToList();
    }

    private Dictionary<Point, int> GetWalkingDistances(List<Point> origins)
    {
        Dictionary<Point, int> distances = new Dictionary<Point, int>();
        Queue<Point> pendingPositions = new Queue<Point>();

        foreach (Point origin in origins)
        {
            if (distances.TryAdd(origin, 0))
                pendingPositions.Enqueue(origin);
        }

        while (pendingPositions.Any())
        {
            Point position = pendingPositions.Dequeue();
            foreach (Point neighbor in PointExtensions.OrthogonalDirections.Select(x => position + x).Where(IsFree))
            {
                if (distances.TryAdd(neighbor, distances[position] + 1))
                    pendingPositions.Enqueue(neighbor);
            }
        }

        return distances;
    }

    //Next to a wall and with all its free neighbors in a single group around it, so they stay connected without this tile.
    private bool IsValidPosition(Point position, int minimumBorderDistance, bool allowsOpenSpace = false)
    {
        int borderDistance = Math.Min(Math.Min(position.X, position.Y), Math.Min(_map.Width - 1 - position.X, _map.Height - 1 - position.Y));
        if (borderDistance < minimumBorderDistance)
            return false;

        if (_map.GetTile(position) is Tile.Door || _exits.Any(x => x.ArrivalPosition == position))
            return false;

        int groups = 0;
        for (int i = 0; i < PointExtensions.NeighborDirections.Length; i++)
        {
            if (IsFree(position + PointExtensions.NeighborDirections[i]) && !IsFree(position + PointExtensions.NeighborDirections[(i + 1) % PointExtensions.NeighborDirections.Length]))
                groups++;
        }

        return (groups == 1 || allowsOpenSpace && groups == 0) && PointExtensions.OrthogonalDirections.Any(x => IsFree(position + x));
    }

    private bool IsFree(Point position)
    {
        return _map.IsWalkable(position) && !_map.IsOccupied(position) && _map.GetTransitionAt(position) is null && _exits.All(x => x.Position != position);
    }
}
