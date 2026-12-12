using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.Demo.Worlds.MapGenerators;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Tests.Worlds;

/// <summary>
/// How many NPCs each kind of map gets, and where. Every check is repeated with many seeds.
/// The maps are checked with loops instead of Assert.All: they are connected with each other in circles, and xUnit crashes when it has to print one.
/// </summary>
public class MapPopulatorTests
{
    private const int Seeds = 15;

    private static World CreateWorld()
    {
        Dictionary<Type, HumanoidBlueprint> blueprints = new Dictionary<Type, HumanoidBlueprint>
        {
            { typeof(Bandit), new BanditBlueprint() },
            { typeof(Guard), new GuardBlueprint() },
        };
        WorldProperties registries = new TestWorldBuilder().WithAllDemoItemTypes().WithAllDemoEnchantments().Build().Properties;

        return new World(new List<PlayerCharacter> { TestCharacters.CreateHero() }, new WorldProperties(registries.CharacterAbilities, registries.ItemEnchantments, registries.ItemTypes, blueprints));
    }

    private static List<Point> PositionsOf<T>(TileMap map)
    {
        return map.Inhabitants.Values.Where(x => x.Object is T).Select(x => x.Position).ToList();
    }

    /// <summary>
    /// The forests and caverns of a generated overworld, already populated.
    /// </summary>
    private static (List<TileMap> Forests, List<TileMap> Caverns) CreateOverworld(int seed)
    {
        Random random = new Random(seed);
        OverworldGenerator generator = new OverworldGenerator(random);
        generator.Surround(new TileMap(new Tile[OverworldGenerator.MapWidth, OverworldGenerator.MapHeight]));
        MapPopulator populator = new MapPopulator(CreateWorld(), random);
        foreach (TileMap forest in generator.Forests)
        {
            populator.PopulateForest(forest);
        }
        foreach (TileMap cavern in generator.Caverns)
        {
            populator.PopulateCavern(cavern);
        }

        return (generator.Forests.ToList(), generator.Caverns.ToList());
    }

    private static void AssertPositionsAreValid(TileMap map)
    {
        HashSet<Point> mainRegion = MapAnalysis.Regions(map, x => x.IsWalkable()).OrderByDescending(x => x.Count).First();

        Assert.All(PositionsOf<BaseNpc>(map).Concat(PositionsOf<BaseAnimal>(map)), position =>
        {
            Assert.Contains(position, mainRegion);
            Assert.True(map.GetTransitionAt(position) is null);
            Assert.NotEqual(Tile.Door, map.GetTile(position));
            Assert.All(map.Transitions.Keys, x => Assert.True(x.Distance(position) >= 10));
            Assert.All(map.BorderingMaps.Keys, x => Assert.False(map.IsOutOfBounds(position + new Point(x.GetDirection().X * 10, x.GetDirection().Y * 10))));
        });
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new MapPopulator(null, new Random(1)));
        Assert.Throws<ArgumentNullException>(() => new MapPopulator(CreateWorld(), null));
    }

    [Fact]
    public void PopulateForest_PlacesWolvesBunniesAndBanditsInValidPositions()
    {
        List<TileMap> forests = Enumerable.Range(0, 3).SelectMany(x => CreateOverworld(x).Forests).ToList();

        forests.ForEach(AssertPositionsAreValid);
        Assert.Equal(new[] { 4, 5, 6 }, forests.Select(x => PositionsOf<Wolf>(x).Count).Distinct().OrderBy(x => x));
        Assert.Equal(new[] { 4, 5, 6 }, forests.Select(x => PositionsOf<Bunny>(x).Count).Distinct().OrderBy(x => x));
        Assert.Equal(new[] { 1, 2 }, forests.Select(x => PositionsOf<Bandit>(x).Count).Distinct().OrderBy(x => x));
        foreach (TileMap forest in forests)
        {
            Assert.True(PositionsOf<Bunny>(forest).All(bunny => PositionsOf<Wolf>(forest).All(wolf => wolf.Distance(bunny) >= 12)), "A bunny is too close to a wolf");
        }
    }

    [Fact]
    public void PopulateCavern_PlacesRatsAndWolvesInValidPositions()
    {
        List<TileMap> caverns = Enumerable.Range(0, 3).SelectMany(x => CreateOverworld(x).Caverns).ToList();

        caverns.ForEach(AssertPositionsAreValid);
        Assert.All(caverns.Select(x => PositionsOf<GiantRat>(x).Count), x => Assert.InRange(x, 7, 12));
        Assert.Equal(new[] { 2, 3 }, caverns.Select(x => PositionsOf<Wolf>(x).Count).Distinct().OrderBy(x => x));
        Assert.Equal(caverns.Select(x => PositionsOf<GiantRat>(x).Count + PositionsOf<Wolf>(x).Count), caverns.Select(x => x.Inhabitants.Count));
    }

    [Fact]
    public void PopulateWithGuards_Castle_PlacesTenNamedAndArmedGuards()
    {
        for (int seed = 0; seed < Seeds; seed++)
        {
            Random random = new Random(seed);
            TileMap castle = new CastleMapGenerator(128, 64, random).Generate();
            Point exit = new TransitionPlacer(castle, random).PlaceExit().Position;
            castle.AddTransition(exit, new MapTransition(castle, exit));

            new MapPopulator(CreateWorld(), random).PopulateWithGuards(castle);

            List<Guard> guards = castle.Inhabitants.Values.Select(x => Assert.IsType<Guard>(x.Object)).ToList();
            Assert.Equal(10, guards.Count);
            Assert.All(guards, x => Assert.False(string.IsNullOrWhiteSpace(x.Name)));
            Assert.All(guards, x => Assert.NotNull(x.GetEquipment(BodyPart.MainHand)));
            AssertPositionsAreValid(castle);
        }
    }

    [Fact]
    public void PopulateWithGuards_ThePlayerIsOnTheMap_KeepsThemAwayFromIt()
    {
        World world = CreateWorld();
        for (int seed = 0; seed < Seeds; seed++)
        {
            TileMap map = new TileMap(new Tile[25, 25]);
            map.AddInhabitant(world.Players[0], new Point(12, 12));

            new MapPopulator(world, new Random(seed)).PopulateWithGuards(map);

            Assert.Equal(10, PositionsOf<Guard>(map).Count);
            Assert.All(PositionsOf<Guard>(map), x => Assert.True(x.Distance(new Point(12, 12)) >= 10));
        }
    }

    [Theory]
    [InlineData(3, 4, 11)]
    [InlineData(8, 0, 7)]
    public void PopulateWithGuards_SmallClosedArea_StaysEmpty(int wallX, int largeAreaStart, int largeAreaEnd)
    {
        for (int seed = 0; seed < Seeds; seed++)
        {
            TileMap map = new TileMap(new Tile[12, 5]);
            for (int y = 0; y < map.Height; y++)
            {
                map.SetTile(wallX, y, Tile.StoneWall);
            }

            new MapPopulator(CreateWorld(), new Random(seed)).PopulateWithGuards(map);

            Assert.Equal(10, PositionsOf<Guard>(map).Count);
            Assert.All(PositionsOf<Guard>(map), x => Assert.InRange(x.X, largeAreaStart, largeAreaEnd));
        }
    }

    [Fact]
    public void PopulateWithGuards_NotEnoughRoom_Throws()
    {
        Assert.Throws<Exception>(() => new MapPopulator(CreateWorld(), new Random(1)).PopulateWithGuards(new TileMap(new Tile[3, 3])));
    }
}
