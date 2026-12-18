using PointExtensions = ConsoleRoguelike.Shared.PointExtensions;

namespace ConsoleRoguelike.Demo.Tests.Fixtures;

/// <summary>
/// Measures generated maps: connected regions, passage widths, tile counts...
/// </summary>
public static class MapAnalysis
{
    public static IEnumerable<Point> Positions(TileMap map)
    {
        return Enumerable.Range(0, map.Width * map.Height).Select(x => new Point(x % map.Width, x / map.Width));
    }

    public static int Count(TileMap map, Func<Tile, bool> predicate)
    {
        return Positions(map).Count(x => predicate(map.GetTile(x)));
    }

    /// <summary>
    /// Groups of orthogonally connected tiles that fulfil the predicate.
    /// </summary>
    public static List<HashSet<Point>> Regions(TileMap map, Func<Tile, bool> predicate, bool ignoreInhabitants = true)
    {
        List<HashSet<Point>> regions = new List<HashSet<Point>>();
        HashSet<Point> pending = Positions(map).Where(x => predicate(map.GetTile(x)) && (ignoreInhabitants || !map.IsOccupied(x))).ToHashSet();

        while (pending.Any())
        {
            HashSet<Point> region = new HashSet<Point>();
            Stack<Point> stack = new Stack<Point>(new[] { pending.First() });
            pending.Remove(stack.Peek());
            while (stack.Any())
            {
                Point position = stack.Pop();
                region.Add(position);
                foreach (Point neighbor in Neighbors(position).Where(x => pending.Remove(x)))
                {
                    stack.Push(neighbor);
                }
            }
            regions.Add(region);
        }

        return regions;
    }

    public static IEnumerable<Point> Neighbors(Point position)
    {
        return PointExtensions.OrthogonalDirections.Select(x => position + x);
    }

    /// <summary>
    /// Steps needed to walk from a tile to each tile that can be reached from it.
    /// </summary>
    public static Dictionary<Point, int> WalkingDistances(TileMap map, Point origin)
    {
        Dictionary<Point, int> distances = new Dictionary<Point, int> { { origin, 0 } };
        Queue<Point> pending = new Queue<Point>(new[] { origin });

        while (pending.Any())
        {
            Point position = pending.Dequeue();
            foreach (Point neighbor in Neighbors(position).Where(x => map.IsWalkable(x) && !distances.ContainsKey(x)))
            {
                distances[neighbor] = distances[position] + 1;
                pending.Enqueue(neighbor);
            }
        }

        return distances;
    }

    /// <summary>
    /// Width of each walkable tile: the side of the largest square of walkable tiles that contains it (up to <paramref name="maxWidth"/>).
    /// </summary>
    public static Dictionary<Point, int> Widths(TileMap map, int maxWidth)
    {
        Dictionary<Point, int> widths = Positions(map).Where(x => map.GetTile(x).IsWalkable() && !map.IsOccupied(x)).ToDictionary(x => x, x => 1);

        for (int size = 2; size <= maxWidth; size++)
        {
            foreach (Point corner in Positions(map))
            {
                List<Point> square = Enumerable.Range(0, size * size).Select(x => corner + new Point(x % size, x / size)).ToList();
                if (square.All(x => widths.ContainsKey(x)))
                    square.ForEach(x => widths[x] = size);
            }
        }

        return widths;
    }

    /// <summary>
    /// The tiles drawn as text, to compare whole maps.
    /// </summary>
    public static string Draw(TileMap map)
    {
        Dictionary<Point, string> inhabitants = map.Inhabitants.Values.ToDictionary(x => x.Position, x => x.Object.GetType().Name);
        return string.Join(",", Positions(map).Select(x => $"{(int)map.GetTile(x)}{inhabitants.GetValueOrDefault(x)}"));
    }
}
