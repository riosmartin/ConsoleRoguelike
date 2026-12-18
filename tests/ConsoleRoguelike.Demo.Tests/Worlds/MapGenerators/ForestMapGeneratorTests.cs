using ConsoleRoguelike.Demo.Worlds.MapGenerators;
using ConsoleRoguelike.Demo.Inhabitants.Resources;

namespace ConsoleRoguelike.Demo.Tests.Worlds.MapGenerators;

public class ForestMapGeneratorTests
{
    private static IEnumerable<TileMap> GenerateMany()
    {
        return Enumerable.Range(0, 100).Select(x => new ForestMapGenerator(120, 60, new Random(x)).Generate());
    }

    [Fact]
    public void Generate_IsMostlyOpenWithTreesAndBouldersAsCover()
    {
        List<TileMap> maps = GenerateMany().ToList();
        int border = 2 * maps[0].Width + 2 * maps[0].Height - 4;
        int interior = maps[0].Width * maps[0].Height - border;
        double meanTrees = maps.Average(map => map.Inhabitants.Values.Count(x => x.Object is Tree));
        double meanBoulders = maps.Average(map => MapAnalysis.Count(map, tile => tile is Tile.Boulder));

        // The previous generator averaged about 989 interior trees and 148 boulders over these seeds.
        Assert.InRange(meanTrees / interior, 0.054, 0.062);
        Assert.InRange(meanBoulders / interior, 0.004, 0.0047);
        Assert.All(maps, map => Assert.Equal(map.Width * map.Height,
            MapAnalysis.Count(map, tile => tile is Tile.DenseUnderbrush or Tile.Boulder or Tile.ForestFloor or Tile.Water or Tile.Bridge)));
    }

    [Fact]
    public void Generate_HasOpenSpaces()
    {
        Assert.All(GenerateMany(), map => Assert.Contains(6, MapAnalysis.Widths(map, 6).Values));
    }

    [Fact]
    public void ValueNoise_IsSmoothAndBetweenZeroAndOne()
    {
        ValueNoise noise = new ValueNoise(50, 50, 10, new Random(3));

        for (int x = 0; x < 49; x++)
        {
            for (int y = 0; y < 50; y++)
            {
                double value = noise.GetValue(new Point(x, y));
                Assert.InRange(value, 0, 1);
                Assert.True(Math.Abs(value - noise.GetValue(new Point(x + 1, y))) < 0.2);
            }
        }
    }

    [Fact]
    public void Generate_OpenBorders_AreWalkableExceptTheirCornersAndTheRestAreClosed()
    {
        for (int seed = 0; seed < 100; seed++)
        {
            TileMap map = new ForestMapGenerator(128, 64, new Random(seed), MapBorder.North, MapBorder.West).Generate();

            Assert.Single(MapAnalysis.Regions(map, x => x.IsWalkable(), false));
            Assert.All(Enumerable.Range(1, 126), x => Assert.True(map.IsWalkable(new Point(x, 0)) && !map.IsWalkable(new Point(x, 63))));
            Assert.All(Enumerable.Range(1, 62), y => Assert.True(map.IsWalkable(new Point(0, y)) && !map.IsWalkable(new Point(127, y))));
            Assert.All(new[] { new Point(0, 0), new Point(127, 0), new Point(0, 63), new Point(127, 63) }, x => Assert.False(map.IsWalkable(x)));
        }
    }

    [Fact]
    public void Generate_RiversAppearInApproximatelyFortyPercentOfForests()
    {
        List<TileMap> maps = GenerateMany().ToList();
        Assert.InRange(maps.Count(map => MapAnalysis.Count(map, tile => tile == Tile.Water) > 0), 25, 55);
        Assert.Contains(maps, map => MapAnalysis.Regions(map, tile => tile is Tile.Water or Tile.Bridge).Count > 1);
    }

    [Theory]
    [InlineData(20, 20)]
    [InlineData(128, 64)]
    public void Generate_RiversAndTreesAreAccessibleWithoutBlockingExits(int width, int height)
    {
        for (int seed = 0; seed < 100; seed++)
        {
            TileMap map = new ForestMapGenerator(width, height, new Random(seed), MapBorder.North, MapBorder.West).Generate();
            HashSet<Point> region = Assert.Single(MapAnalysis.Regions(map, tile => tile.IsWalkable(), false));
            foreach (HashSet<Point> river in MapAnalysis.Regions(map, tile => tile is Tile.Water or Tile.Bridge))
            {
                Assert.All(river, point => Assert.True(point.X > 0 && point.Y > 0 && point.X < width - 1 && point.Y < height - 1));
                Assert.Contains(river, point => map.GetTile(point) == Tile.Bridge);
                Assert.Contains(river, point => map.GetInhabitantAt(point) is SmallFishingSpot or BigFishingSpot);
            }
            foreach (var inhabitant in map.Inhabitants.Values)
            {
                Assert.Contains(MapAnalysis.Neighbors(inhabitant.Position), region.Contains);
                Assert.Equal(inhabitant.Object is Tree ? Tile.ForestFloor : Tile.Water, map.GetTile(inhabitant.Position));
            }
            if (width == 128)
                Assert.True(map.IsWalkable(new ConsoleRoguelike.Demo.Worlds.TransitionPlacer(map, new Random(seed)).PlaceRandomExit(8).Position));
        }
    }
}
