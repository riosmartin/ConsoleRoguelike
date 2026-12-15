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

    /// <param name="avoidsTransitions">Transitions can't be walked through either, for who mustn't stand in them.</param>
    public WalkingDistances(TileMap map, IEnumerable<Point> origins, int maxDistance, Character ignoredCharacter = null, bool avoidsTransitions = false)
        : this(map, origins, maxDistance, map.Inhabitants.Values.Where(x => x.Object.Id != ignoredCharacter?.Id).Select(x => x.Position).ToHashSet(), avoidsTransitions)
    {

    }

    /// <summary>
    /// The distances through everything that moves: only what stays where it is, like a signpost, and transitions are in the way.
    /// </summary>
    public static WalkingDistances IgnoringCharacters(TileMap map, IEnumerable<Point> origins)
    {
        HashSet<Point> occupiedPositions = map.Inhabitants.Values.Where(x => x.Object is not Character).Select(x => x.Position).ToHashSet();
        return new WalkingDistances(map, origins, int.MaxValue, occupiedPositions, true);
    }

    private WalkingDistances(TileMap map, IEnumerable<Point> origins, int maxDistance, HashSet<Point> occupiedPositions, bool avoidsTransitions)
    {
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
                if (avoidsTransitions && map.GetTransitionAt(neighbor) is not null)
                    continue;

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
