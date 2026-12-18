using ConsoleRoguelike.Demo.Inhabitants.Resources;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Demo.Worlds.MapGenerators;

/// <summary>
/// A forest of open spaces with trees and boulders that provide cover. Noise sets how dense the trees are in each place,
/// which creates clearings and thickets. The open borders are fully walkable, except their corners, to connect them with other maps.
/// </summary>
public class ForestMapGenerator : BaseMapGenerator
{
    private const int LargeNoiseScale = 12;
    private const int SmallNoiseScale = 5;
    private const double LargeNoiseWeight = 0.7;
    private const double ClearingMaxNoise = 0.45;
    private const double WoodsMaxNoise = 0.6;
    private const double ClearingTreeChance = 0.0083;
    private const double WoodsTreeChance = 0.0498;
    private const double ThicketTreeChance = 0.1411;
    private const int TilesPerBoulderCluster = 550;
    private const int MaxBouldersPerCluster = 4;

    private readonly MapBorder[] _openBorders;
    private readonly HashSet<Point> _trees = new HashSet<Point>();
    private readonly HashSet<Point> _riverBanks = new HashSet<Point>();
    private readonly List<List<Point>> _rivers = new List<List<Point>>();

    public ForestMapGenerator(int width, int height, Random random, params MapBorder[] openBorders) : base(width, height, random, new Point(20, 20))
    {
        _openBorders = openBorders ?? throw new ArgumentNullException(nameof(openBorders));
    }

    protected override Tile FillingTile => Tile.DenseUnderbrush;

    protected override void Build()
    {
        _trees.Clear();
        _rivers.Clear();
        _riverBanks.Clear();
        FillArea(new Rectangle(1, 1, _width - 2, _height - 2), Tile.ForestFloor);
        AddRivers();
        AddTrees();

        foreach (MapBorder border in _openBorders)
        {
            FillArea(GetBorderArea(border), Tile.ForestFloor);
        }

        for (int i = 0; i < _width * _height / TilesPerBoulderCluster; i++)
        {
            AddBoulderCluster();
        }

        FillUnreachableRegions();
    }

    protected override TileMap CreateMap()
    {
        foreach (Point tree in _trees)
            SetTile(tree, Tile.ForestFloor);

        TileMap map = new TileMap(_tiles);
        foreach (Point tree in _trees)
            map.AddInhabitant(new Tree(Guid.NewGuid()), tree);

        foreach (List<Point> river in _rivers)
        {
            List<Point> positions = Shuffle(river.Where(x => GetTile(x) == Tile.Water &&
                PointExtensions.OrthogonalDirections.Any(d => IsFree(map, x + d))));
            int count = Math.Max(1, positions.Count / 6);
            foreach (Point position in positions.Take(count))
            {
                BaseResourceNode fish = Chance(0.75) ? new SmallFishingSpot(Guid.NewGuid()) : new BigFishingSpot(Guid.NewGuid());
                map.AddInhabitant(fish, position);
            }
        }

        return map;
    }

    private static bool IsFree(TileMap map, Point position) => map.IsWalkable(position) && !map.IsOccupied(position);

    private void AddRivers()
    {
        if (!Chance(0.4))
            return;

        double countRoll = _random.NextDouble();
        int count = countRoll < 0.7 ? 1 : countRoll < 0.95 ? 2 : 3;
        for (int i = 0; i < count; i++)
        {
            bool built = false;
            for (int attempt = 0; attempt < 20 && !built; attempt++)
                built = TryAddRiver(Chance(0.5), false);

            //The first river must exist when this forest was selected. The layout is still empty if all attempts failed.
            if (!built && i == 0)
                TryAddRiver(true, true);
        }
    }

    private bool TryAddRiver(bool horizontal, bool shortRiver)
    {
        int alongSize = horizontal ? _width : _height;
        int acrossSize = horizontal ? _height : _width;
        int maxLength = Math.Min(35, alongSize - 6);
        int length = shortRiver ? 6 : RandomInt(Math.Min(12, maxLength), maxLength);
        int width = shortRiver ? 1 : RandomInt(1, 2);
        int start = RandomInt(2, alongSize - length - 2);
        int offset = RandomInt(2, acrossSize - width - 2);
        int[] crossings = length >= 28 ? new[] { length / 3, 2 * length / 3 } : new[] { length / 2 };
        HashSet<Point> channel = new HashSet<Point>();
        List<Point> bridge = new List<Point>();

        Point Position(int along, int across) => horizontal ? new Point(along, across) : new Point(across, along);

        for (int step = 0; step < length; step++)
        {
            int previousOffset = offset;
            if (!shortRiver && crossings.All(x => Math.Abs(step - x) > 1) && Chance(0.25))
                offset = Math.Clamp(offset + (Chance(0.5) ? 1 : -1), 2, acrossSize - width - 2);

            for (int across = Math.Min(offset, previousOffset); across < Math.Max(offset, previousOffset) + width; across++)
                channel.Add(Position(start + step, across));

            if (crossings.Contains(step))
            {
                for (int across = offset; across < offset + width; across++)
                    bridge.Add(Position(start + step, across));
            }
        }

        //Keep a bank between independent rivers, including where a bridge crosses them.
        if (channel.Any(x => GetTile(x) != Tile.ForestFloor || _riverBanks.Contains(x)))
            return false;

        foreach (Point position in channel)
            SetTile(position, bridge.Contains(position) ? Tile.Bridge : Tile.Water);

        //Even two channels that touch only diagonally can enclose a patch of land. Check the layout before adding obstacles.
        if (GetWalkableRegions().Count != 1)
        {
            foreach (Point position in channel)
                SetTile(position, Tile.ForestFloor);
            return false;
        }

        foreach (Point position in channel.SelectMany(x => PointExtensions.OrthogonalDirections.Select(d => x + d)))
        {
            if (GetTile(position) == Tile.ForestFloor)
                _riverBanks.Add(position);
        }

        _rivers.Add(channel.ToList());
        return true;
    }

    private Rectangle GetBorderArea(MapBorder border)
    {
        return border switch
        {
            MapBorder.North => new Rectangle(1, 0, _width - 2, 1),
            MapBorder.East => new Rectangle(_width - 1, 1, 1, _height - 2),
            MapBorder.South => new Rectangle(1, _height - 1, _width - 2, 1),
            MapBorder.West => new Rectangle(0, 1, 1, _height - 2),
            _ => throw new Exception("Invalid map border detected"),
        };
    }

    private void AddTrees()
    {
        ValueNoise largeNoise = new ValueNoise(_width, _height, LargeNoiseScale, _random);
        ValueNoise smallNoise = new ValueNoise(_width, _height, SmallNoiseScale, _random);

        foreach (Point position in new Rectangle(1, 1, _width - 2, _height - 2).Positions())
        {
            if (GetTile(position) != Tile.ForestFloor || _riverBanks.Contains(position))
                continue;

            double noise = LargeNoiseWeight * largeNoise.GetValue(position) + (1 - LargeNoiseWeight) * smallNoise.GetValue(position);
            if (Chance(GetTreeChance(noise)))
            {
                _trees.Add(position);
                SetTile(position, Tile.DenseUnderbrush);
            }
        }
    }

    private static double GetTreeChance(double noise)
    {
        if (noise < ClearingMaxNoise)
            return ClearingTreeChance;

        return noise < WoodsMaxNoise ? WoodsTreeChance : ThicketTreeChance;
    }

    private void AddBoulderCluster()
    {
        Point position = new Point(RandomInt(2, _width - 3), RandomInt(2, _height - 3));
        int boulderCount = RandomInt(1, MaxBouldersPerCluster);

        for (int i = 0; i < boulderCount; i++)
        {
            if (GetTile(position) is Tile.ForestFloor or Tile.DenseUnderbrush && !_riverBanks.Contains(position))
            {
                _trees.Remove(position);
                SetTile(position, Tile.Boulder);
            }

            int step = Chance(0.5) ? 1 : -1;
            position = Chance(0.5)
                ? new Point(Math.Clamp(position.X + step, 1, _width - 2), position.Y)
                : new Point(position.X, Math.Clamp(position.Y + step, 1, _height - 2));
        }
    }

    private void FillUnreachableRegions()
    {
        List<List<Point>> regions = GetWalkableRegions();
        //Keep protected river banks, bridges and open borders connected, even if a thicket cut one off.
        while (regions.Skip(1).FirstOrDefault(region => region.Any(x => _riverBanks.Contains(x) || !IsInsideBorder(x) || GetTile(x) == Tile.Bridge)) is { } isolated)
        {
            ConnectRegion(isolated, regions[0].ToHashSet());
            regions = GetWalkableRegions();
        }

        foreach (Point position in regions.Skip(1).SelectMany(x => x))
        {
            SetTile(position, Tile.DenseUnderbrush);
        }

        _trees.RemoveWhere(x => !PointExtensions.OrthogonalDirections.Any(d => GetTile(x + d).IsWalkable()));
    }

    private void ConnectRegion(List<Point> isolated, HashSet<Point> destination)
    {
        Queue<Point> pending = new Queue<Point>(isolated);
        Dictionary<Point, Point> previous = isolated.ToDictionary(x => x, x => x);
        while (pending.Count > 0)
        {
            Point position = pending.Dequeue();
            if (destination.Contains(position))
            {
                //Clear only a path through the vegetation or boulders. Water and bridges keep their geometry.
                while (previous[position] != position)
                {
                    if (GetTile(position) is Tile.DenseUnderbrush or Tile.Boulder)
                    {
                        _trees.Remove(position);
                        SetTile(position, Tile.ForestFloor);
                    }
                    position = previous[position];
                }
                return;
            }

            foreach (Point neighbor in PointExtensions.OrthogonalDirections.Select(x => position + x))
            {
                if (neighbor.X < 0 || neighbor.Y < 0 || neighbor.X >= _width || neighbor.Y >= _height ||
                    GetTile(neighbor) == Tile.Water || (!IsInsideBorder(neighbor) && !GetTile(neighbor).IsWalkable()))
                    continue;

                if (previous.TryAdd(neighbor, position))
                    pending.Enqueue(neighbor);
            }
        }

        throw new InvalidOperationException("Could not connect a protected forest area");
    }
}
