using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.Demo.Worlds.MapGenerators;
using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.Demo.Tests.Worlds.MapGenerators;

/// <summary>
/// What every generated map must fulfil, whatever its kind, size and seed.
/// </summary>
public class MapGeneratorsTests
{
    private const int SeedCount = 60;

    public static TheoryData<string, int, int> KindsAndSizes
    {
        get
        {
            TheoryData<string, int, int> data = new TheoryData<string, int, int>();
            foreach (string kind in new[] { "Cavern", "Castle", "Forest" })
            {
                data.Add(kind, 100, 50);
                data.Add(kind, 30, 20);
                data.Add(kind, 45, 70);
            }
            return data;
        }
    }

    private static MapGenerator Create(string kind, int width, int height, Random random)
    {
        return kind switch
        {
            "Cavern" => new CavernMapGenerator(width, height, random),
            "Castle" => new CastleMapGenerator(width, height, random),
            _ => new ForestMapGenerator(width, height, random),
        };
    }

    [Theory]
    [MemberData(nameof(KindsAndSizes))]
    public void Generate_IsClosedAndFullyConnected(string kind, int width, int height)
    {
        for (int seed = 0; seed < SeedCount; seed++)
        {
            TileMap map = Create(kind, width, height, new Random(seed)).Generate();

            Assert.Equal(width, map.Width);
            Assert.Equal(height, map.Height);
            Assert.DoesNotContain(MapAnalysis.Positions(map), x => (x.X == 0 || x.Y == 0 || x.X == width - 1 || x.Y == height - 1) && map.GetTile(x).IsWalkable());
            Assert.Single(MapAnalysis.Regions(map, x => x.IsWalkable(), false));
            if (kind == "Forest")
                Assert.All(map.Inhabitants.Values, x => Assert.IsAssignableFrom<ResourceNode>(x.Object));
            else
                Assert.Empty(map.Inhabitants);
            Assert.Empty(map.ItemContainers);
            Assert.Empty(map.Transitions);
        }
    }

    [Theory]
    [InlineData("Cavern")]
    [InlineData("Castle")]
    [InlineData("Forest")]
    public void Generate_TheSeedDecidesTheMap(string kind)
    {
        string map = MapAnalysis.Draw(Create(kind, 60, 40, new Random(7)).Generate());

        Assert.Equal(map, MapAnalysis.Draw(Create(kind, 60, 40, new Random(7)).Generate()));
        Assert.NotEqual(map, MapAnalysis.Draw(Create(kind, 60, 40, new Random(8)).Generate()));
    }

    [Theory]
    [InlineData("Cavern", 29, 20)]
    [InlineData("Cavern", 30, 19)]
    [InlineData("Castle", 29, 20)]
    [InlineData("Castle", 30, 19)]
    [InlineData("Forest", 19, 20)]
    [InlineData("Forest", 20, 19)]
    public void Constructor_TooSmall_Throws(string kind, int width, int height)
    {
        Assert.Throws<ArgumentException>(() => Create(kind, width, height, new Random(1)));
    }

    [Fact]
    public void Constructor_NullRandom_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new CavernMapGenerator(100, 50, null));
    }

    [Fact]
    public void Generate_CalledTwice_CreatesIndependentMaps()
    {
        CavernMapGenerator generator = new CavernMapGenerator(60, 40, new Random(1));
        TileMap first = generator.Generate();
        string firstTiles = MapAnalysis.Draw(first);

        TileMap second = generator.Generate();

        Assert.Equal(firstTiles, MapAnalysis.Draw(first));
        Assert.NotEqual(firstTiles, MapAnalysis.Draw(second));
    }
}
