using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.Demo.Worlds.MapGenerators;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Tests.Worlds;

public class TransitionPlacerTests
{
    private static TileMap CreateMap(params string[] rows)
    {
        Tile[,] tiles = new Tile[rows[0].Length, rows.Length];
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                tiles[x, y] = rows[y][x] switch { '#' => Tile.StoneWall, '+' => Tile.Door, _ => Tile.StoneFloor };
            }
        }
        return new TileMap(tiles);
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new TransitionPlacer(null, new Random()));
        Assert.Throws<ArgumentNullException>(() => new TransitionPlacer(CreateMap("."), null));
        Assert.Throws<ArgumentNullException>(() => new MapExit(null, new Point(0, 0), new Point(0, 1)));
    }

    [Fact]
    public void PlaceExit_Corridor_UsesItsEndsOnly()
    {
        TransitionPlacer placer = new TransitionPlacer(CreateMap("########", "#......#", "########"), new Random(1));

        MapExit first = placer.PlaceExit();
        MapExit second = placer.PlaceExit();

        Assert.Equal(new[] { 1, 6 }, new[] { first.Position.X, second.Position.X }.OrderBy(x => x));
        Assert.Equal(new[] { 2, 5 }, new[] { first.ArrivalPosition.X, second.ArrivalPosition.X }.OrderBy(x => x));
    }

    [Fact]
    public void PlaceExit_NeverOnADoorNorInFrontOfIt()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            TransitionPlacer placer = new TransitionPlacer(CreateMap("#######", "#..#..#", "#..+..#", "#..#..#", "#######"), new Random(seed));

            List<Point> positions = new List<Point> { placer.PlaceExit().Position, placer.PlaceExit().Position };

            Assert.DoesNotContain(positions, x => x.Y == 2 && x.X is 2 or 3 or 4);
        }
    }

    [Fact]
    public void PlaceExit_NoRoomLeft_Throws()
    {
        TransitionPlacer placer = new TransitionPlacer(CreateMap("####", "#..#", "####"), new Random(1));
        placer.PlaceExit();

        Assert.Throws<Exception>(() => placer.PlaceExit());
        Assert.Throws<Exception>(() => new TransitionPlacer(CreateMap("##", "##"), new Random(1)).PlaceExit());
    }

    public static TheoryData<string> Kinds => new TheoryData<string> { "Cavern", "Castle", "Forest" };

    [Theory]
    [MemberData(nameof(Kinds))]
    public void PlaceExit_GeneratedMaps_ExitsDontSplitTheMapAndAreFarFromEachOther(string kind)
    {
        for (int seed = 0; seed < 60; seed++)
        {
            Random random = new Random(seed);
            MapGenerator generator = kind switch
            {
                "Cavern" => new CavernMapGenerator(100, 50, random),
                "Castle" => new CastleMapGenerator(100, 50, random),
                _ => new ForestMapGenerator(120, 60, random),
            };
            TileMap map = generator.Generate();
            TransitionPlacer placer = new TransitionPlacer(map, random);

            List<MapExit> exits = Enumerable.Range(0, 3).Select(_ => placer.PlaceExit()).ToList();

            Assert.All(exits, x => Assert.True(x.Position.IsAdjacent(x.ArrivalPosition)));
            Assert.All(exits, x => Assert.All(exits.Where(y => y != x), y => Assert.True(MapAnalysis.WalkingDistances(map, x.Position)[y.Position] > 20, $"Seed {seed}: {x.Position} and {y.Position}")));
            exits.ForEach(x => map.SetTile(x.Position.X, x.Position.Y, Tile.StoneWall));
            HashSet<Point> region = Assert.Single(MapAnalysis.Regions(map, x => x.IsWalkable()));
            Assert.All(exits, x => Assert.Contains(x.ArrivalPosition, region));
        }
    }

    [Fact]
    public void PlaceRandomExit_KeepsTheDistanceToTheBordersAndDoesntSplitTheMap()
    {
        for (int seed = 0; seed < 60; seed++)
        {
            TileMap map = new ForestMapGenerator(60, 40, new Random(seed), MapBorder.East).Generate();

            MapExit exit = new TransitionPlacer(map, new Random(seed)).PlaceRandomExit(8);

            Assert.InRange(exit.Position.X, 8, 51);
            Assert.InRange(exit.Position.Y, 8, 31);
            map.SetTile(exit.Position.X, exit.Position.Y, Tile.Boulder);
            Assert.Contains(exit.ArrivalPosition, Assert.Single(MapAnalysis.Regions(map, x => x.IsWalkable())));
        }
    }

    [Fact]
    public void PlaceRandomExit_MapTooSmallForTheDistance_Throws()
    {
        Assert.Throws<Exception>(() => new TransitionPlacer(CreateMap("####", "#..#", "####"), new Random(1)).PlaceRandomExit(5));
    }

    [Fact]
    public void PlaceExit_OpenBorder_IsNeverUsed()
    {
        for (int seed = 0; seed < 60; seed++)
        {
            TileMap map = new ForestMapGenerator(60, 40, new Random(seed), MapBorder.East, MapBorder.North).Generate();

            MapExit exit = new TransitionPlacer(map, new Random(seed)).PlaceExit();

            Assert.True(exit.Position.X < 59 && exit.Position.Y > 0);
        }
    }
}
