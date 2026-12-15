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

    public ForestMapGenerator(int width, int height, Random random, params MapBorder[] openBorders) : base(width, height, random, new Point(20, 20))
    {
        _openBorders = openBorders ?? throw new ArgumentNullException(nameof(openBorders));
    }

    protected override Tile FillingTile => Tile.Tree;

    protected override void Build()
    {
        FillArea(new Rectangle(1, 1, _width - 2, _height - 2), Tile.ForestFloor);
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
            double noise = LargeNoiseWeight * largeNoise.GetValue(position) + (1 - LargeNoiseWeight) * smallNoise.GetValue(position);
            if (Chance(GetTreeChance(noise)))
                SetTile(position, Tile.Tree);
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
            SetTile(position, Tile.Boulder);

            int step = Chance(0.5) ? 1 : -1;
            position = Chance(0.5)
                ? new Point(Math.Clamp(position.X + step, 1, _width - 2), position.Y)
                : new Point(position.X, Math.Clamp(position.Y + step, 1, _height - 2));
        }
    }

    private void FillUnreachableRegions()
    {
        foreach (Point position in GetWalkableRegions().Skip(1).SelectMany(x => x))
        {
            SetTile(position, Tile.Tree);
        }
    }
}
