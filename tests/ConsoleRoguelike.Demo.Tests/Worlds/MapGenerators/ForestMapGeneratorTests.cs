using ConsoleRoguelike.Demo.Worlds.MapGenerators;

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
        Assert.All(GenerateMany(), map =>
        {
            int size = map.Width * map.Height;
            int trees = MapAnalysis.Count(map, x => x is Tile.Tree);
            int boulders = MapAnalysis.Count(map, x => x is Tile.Boulder);

            Assert.Equal(size, trees + boulders + MapAnalysis.Count(map, x => x is Tile.ForestFloor));
            Assert.InRange((trees + boulders) / (double)size, 0.12, 0.35);
            Assert.InRange(boulders, 65, 260);
        });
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

            Assert.Single(MapAnalysis.Regions(map, x => x.IsWalkable()));
            Assert.All(Enumerable.Range(1, 126), x => Assert.True(map.IsWalkable(new Point(x, 0)) && !map.IsWalkable(new Point(x, 63))));
            Assert.All(Enumerable.Range(1, 62), y => Assert.True(map.IsWalkable(new Point(0, y)) && !map.IsWalkable(new Point(127, y))));
            Assert.All(new[] { new Point(0, 0), new Point(127, 0), new Point(0, 63), new Point(127, 63) }, x => Assert.False(map.IsWalkable(x)));
        }
    }
}
