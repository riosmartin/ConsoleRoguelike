using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Demo.Worlds.MapGenerators;

/// <summary>
/// Base of the procedural generators. The same size and random seed always produce the same map.
/// Generated maps are closed by their border, unless the generator allows to open it, and every walkable tile can be reached from any other.
/// </summary>
public abstract class BaseMapGenerator : MapGenerator
{
    protected readonly Random _random;
    protected readonly int _width;
    protected readonly int _height;
    protected Tile[,] _tiles;

    protected BaseMapGenerator(int width, int height, Random random, Point minimumSize)
    {
        if (width < minimumSize.X || height < minimumSize.Y)
            throw new ArgumentException($"The map must be at least {minimumSize.X}x{minimumSize.Y}");

        _random = random ?? throw new ArgumentNullException(nameof(random));
        _width = width;
        _height = height;
    }

    protected abstract Tile FillingTile { get; }

    public TileMap Generate()
    {
        _tiles = new Tile[_width, _height];
        FillArea(new Rectangle(0, 0, _width, _height), FillingTile);
        Build();

        return CreateMap();
    }

    protected virtual TileMap CreateMap() => new TileMap(_tiles);

    /// <summary>
    /// Builds the map over the tiles, which are all the filling tile when this is called.
    /// </summary>
    protected abstract void Build();

    protected void FillArea(Rectangle area, Tile tile)
    {
        foreach (Point position in area.Positions())
        {
            SetTile(position, tile);
        }
    }

    protected Tile GetTile(Point position)
    {
        return _tiles[position.X, position.Y];
    }

    protected void SetTile(Point position, Tile tile)
    {
        _tiles[position.X, position.Y] = tile;
    }

    protected bool IsInsideBorder(Point position)
    {
        return position.X > 0 && position.Y > 0 && position.X < _width - 1 && position.Y < _height - 1;
    }

    protected bool Chance(double probability)
    {
        return _random.NextDouble() < probability;
    }

    protected int RandomInt(int minValue, int maxValue)
    {
        return _random.Next(minValue, maxValue + 1);
    }

    protected List<T> Shuffle<T>(IEnumerable<T> elements)
    {
        return elements.OrderBy(x => _random.Next()).ToList();
    }

    /// <summary>
    /// Groups of walkable tiles connected with each other, from the largest to the smallest.
    /// </summary>
    protected List<List<Point>> GetWalkableRegions()
    {
        List<List<Point>> regions = new List<List<Point>>();
        HashSet<Point> visitedPositions = new HashSet<Point>();

        foreach (Point position in new Rectangle(0, 0, _width, _height).Positions())
        {
            if (GetTile(position).IsWalkable() && visitedPositions.Add(position))
                regions.Add(GetWalkableRegion(position, visitedPositions));
        }

        return regions.OrderByDescending(x => x.Count).ToList();
    }

    private List<Point> GetWalkableRegion(Point origin, HashSet<Point> visitedPositions)
    {
        List<Point> region = new List<Point> { origin };

        for (int i = 0; i < region.Count; i++)
        {
            foreach (Point direction in PointExtensions.OrthogonalDirections)
            {
                Point neighbor = region[i] + direction;
                if (neighbor.X < 0 || neighbor.Y < 0 || neighbor.X >= _width || neighbor.Y >= _height)
                    continue;

                if (GetTile(neighbor).IsWalkable() && visitedPositions.Add(neighbor))
                    region.Add(neighbor);
            }
        }

        return region;
    }
}
