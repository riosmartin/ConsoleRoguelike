using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// The walking distance from the nearest of several origins to every tile that can be reached from them, up to a maximum.
/// Occupied tiles can't be walked through, except the one of the ignored character.
/// </summary>
public class WalkingDistances
{
    private readonly Dictionary<Point, int> _distances = new Dictionary<Point, int>();
    public IReadOnlyCollection<Point> Positions => _distances.Keys;

    public WalkingDistances(TileMap map, IEnumerable<Point> origins, int maxDistance, Character ignoredCharacter = null)
    {
        HashSet<Point> occupiedPositions = map.Inhabitants.Values.Where(x => x.Object.Id != ignoredCharacter?.Id).Select(x => x.Position).ToHashSet();
        Queue<Point> pendingPositions = new Queue<Point>();

        foreach (Point origin in origins)
        {
            if (_distances.TryAdd(origin, 0))
                pendingPositions.Enqueue(origin);
        }

        while (pendingPositions.Any())
        {
            Point position = pendingPositions.Dequeue();
            if (_distances[position] == maxDistance)
                continue;

            foreach (Point neighbor in PointExtensions.OrthogonalDirections.Select(x => position + x))
            {
                if (map.IsWalkable(neighbor) && !occupiedPositions.Contains(neighbor) && _distances.TryAdd(neighbor, _distances[position] + 1))
                    pendingPositions.Enqueue(neighbor);
            }
        }
    }

    /// <summary>
    /// The distance to a tile, or null if it can't be reached.
    /// </summary>
    public int? Get(Point position)
    {
        return _distances.TryGetValue(position, out int distance) ? distance : null;
    }

    /// <summary>
    /// The steps from the nearest origin, which isn't included, to a tile that can be reached.
    /// </summary>
    public List<Point> GetPathTo(Point destination)
    {
        List<Point> path = new List<Point>();
        Point position = destination;

        while (_distances[position] > 0)
        {
            path.Insert(0, position);
            position = PointExtensions.OrthogonalDirections.Select(x => position + x).First(x => Get(x) == _distances[position] - 1);
        }

        return path;
    }
}
