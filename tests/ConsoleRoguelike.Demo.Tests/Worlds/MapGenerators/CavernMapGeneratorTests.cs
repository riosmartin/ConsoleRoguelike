using ConsoleRoguelike.Demo.Worlds.MapGenerators;

namespace ConsoleRoguelike.Demo.Tests.Worlds.MapGenerators;

public class CavernMapGeneratorTests
{
    private static IEnumerable<TileMap> GenerateMany()
    {
        return Enumerable.Range(0, 100).Select(x => new CavernMapGenerator(100, 50, new Random(x)).Generate());
    }

    [Fact]
    public void Generate_PassagesAreMostlyTwoOrThreeTilesWide()
    {
        Assert.All(GenerateMany(), map =>
        {
            Dictionary<Point, int> widths = MapAnalysis.Widths(map, 5);

            Assert.DoesNotContain(1, widths.Values);
            Assert.DoesNotContain(5, widths.Values);
            Assert.True(widths.Values.Count(x => x <= 3) >= widths.Count * 0.95, "Too much of the cavern is wider than 3 tiles");
        });
    }

    [Fact]
    public void Generate_OnlyHasCavernTilesAndUsesTheWholeMap()
    {
        Assert.All(GenerateMany(), map =>
        {
            List<Point> floor = MapAnalysis.Positions(map).Where(x => map.GetTile(x) is Tile.CavernFloor).ToList();

            Assert.Equal(map.Width * map.Height, floor.Count + MapAnalysis.Count(map, x => x is Tile.CavernWall));
            Assert.InRange(floor.Count / (double)(map.Width * map.Height), 0.15, 0.35);
            Assert.True(floor.Min(x => x.X) < 15 && floor.Max(x => x.X) > 85 && floor.Min(x => x.Y) < 12 && floor.Max(x => x.Y) > 38);
        });
    }
}
