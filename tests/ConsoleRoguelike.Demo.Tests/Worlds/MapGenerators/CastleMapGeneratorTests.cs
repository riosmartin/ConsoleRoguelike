using ConsoleRoguelike.Demo.Worlds.MapGenerators;

namespace ConsoleRoguelike.Demo.Tests.Worlds.MapGenerators;

public class CastleMapGeneratorTests
{
    private static IEnumerable<TileMap> GenerateMany()
    {
        return Enumerable.Range(0, 100).Select(x => new CastleMapGenerator(100, 50, new Random(x)).Generate());
    }

    [Fact]
    public void Generate_HasManyRoomsEachWithDoorsToAHallway()
    {
        Assert.All(GenerateMany(), map =>
        {
            List<HashSet<Point>> rooms = MapAnalysis.Regions(map, x => x is Tile.TiledFloor);
            List<Point> doors = MapAnalysis.Positions(map).Where(x => map.GetTile(x) is Tile.Door).ToList();

            Assert.True(rooms.Count >= 15, $"Only {rooms.Count} rooms");
            Assert.All(rooms, x => Assert.InRange(doors.Count(door => MapAnalysis.Neighbors(door).Any(x.Contains)), 1, 2));
            Assert.All(doors, door =>
            {
                Assert.Single(MapAnalysis.Neighbors(door), x => map.GetTile(x) is Tile.TiledFloor);
                Assert.Single(MapAnalysis.Neighbors(door), x => map.GetTile(x) is Tile.StonePath);
            });
        });
    }

    [Fact]
    public void Generate_TheHallwaysAreAllConnected()
    {
        Assert.All(GenerateMany(), map => Assert.Single(MapAnalysis.Regions(map, x => x is Tile.StonePath)));
    }

    [Fact]
    public void Generate_RoomsHaveAMinimumSizeAndTheLargeOnesHavePillars()
    {
        Assert.All(GenerateMany(), map => Assert.All(MapAnalysis.Regions(map, x => x is Tile.TiledFloor), room =>
        {
            int width = room.Max(x => x.X) - room.Min(x => x.X) + 1;
            int height = room.Max(x => x.Y) - room.Min(x => x.Y) + 1;
            int pillars = width * height - room.Count;

            Assert.True(width >= 6 && height >= 4, $"Room of {width}x{height}");
            Assert.Equal(width >= 9 && height >= 7, pillars > 0);
            Assert.True(pillars <= room.Count / 6);
        }));
    }
}
