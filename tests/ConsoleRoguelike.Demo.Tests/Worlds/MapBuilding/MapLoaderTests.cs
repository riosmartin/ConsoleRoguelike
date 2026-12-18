using ConsoleRoguelike.Demo.Worlds.MapBuilding;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Tests.Worlds.MapBuilding;

/// <summary>
/// Loads the real embedded Lindernix level with the real Demo blueprints.
/// </summary>
public class MapLoaderTests
{
    private const string LindernixResource = "ConsoleRoguelike.Demo.Files.Ogmo.Levels.Lindernix.json";
    private static readonly Guid RickardId = new Guid("4aeaf7a4-3399-4762-bb89-84d878259039");
    private static readonly Point HeroStartPosition = new Point(8, 34);
    private static readonly Point CastleEntrancePosition = new Point(63, 8);

    private readonly TileMap _map;

    public MapLoaderTests()
    {
        _map = new MapLoader().LoadMap(LindernixResource, CreateWorld());
    }

    private static World CreateWorld()
    {
        List<Type> itemTypes = typeof(Hero).Assembly.GetTypes().Where(x => typeof(Item).IsAssignableFrom(x) && !x.IsAbstract && !x.IsInterface).ToList();
        WorldProperties properties = new WorldProperties(new CharacterAbilities(new Dictionary<Type, CharacterAbility>()),
                                                         new ItemEnchantments(new List<ItemEnchantment> { new ArcanistEnchantment(), new GildedEnchantment(), new WardingEnchantment(), new ArchmageEnchantment(), new ScoutingEnchantment() }),
                                                         itemTypes,
                                                         new Dictionary<Type, HumanoidBlueprint>
                                                         {
                                                             { typeof(Bandit), new BanditBlueprint() },
                                                             { typeof(Blacksmith), new BlacksmithBlueprint() },
                                                             { typeof(Citizen), new CitizenBlueprint() },
                                                             { typeof(Alchemist), new AlchemistBlueprint() },
                                                             { typeof(MagicMerchant), new MagicMerchantBlueprint() },
                                                             { typeof(FoodVendor), new FoodVendorBlueprint() },
                                                             { typeof(Jeweller), new JewellerBlueprint() },
                                                             { typeof(Innkeeper), new InnkeeperBlueprint() },
                                                             { typeof(Banker), new BankerBlueprint() },
                                                             { typeof(TownCrier), new TownCrierBlueprint() },
                                                             { typeof(GeneralTrader), new GeneralTraderBlueprint() },
                                                         },
                                                         new CraftingRecipes(Array.Empty<Recipe>()));
        return new World(new List<PlayerCharacter> { TestCharacters.CreateHero() }, properties);
    }

    private IEnumerable<T> InhabitantsOf<T>()
    {
        return _map.Inhabitants.Values.Select(x => x.Object).OfType<T>();
    }

    [Fact]
    public void LoadMap_HasTheLevelSize()
    {
        Assert.Equal(128, _map.Width);
        Assert.Equal(64, _map.Height);
    }

    [Fact]
    public void LoadMap_EveryTileIsAKnownTile()
    {
        Assert.All(_map.Tiles.Cast<Tile>().Distinct(), x => Assert.True(Enum.IsDefined(x), $"Unknown tile index {(int)x}"));
    }

    [Fact]
    public void LoadMap_HasTheTilesOfTheLevel()
    {
        Assert.Equal(Tile.StonePath, _map.GetTile(HeroStartPosition));
        Assert.Equal(Tile.CastleEntrance, _map.GetTile(CastleEntrancePosition));
        Assert.Equal(Tile.GrassFloor, _map.GetTile(new Point(2, 1)));
        Assert.Equal(Tile.Water, _map.GetTile(new Point(63, 32)));
        Assert.Equal(Tile.Statue, _map.GetTile(new Point(63, 34)));
        Assert.Equal(Tile.Counter, _map.GetTile(new Point(47, 42)));
        Assert.Equal(Tile.CastleWall, _map.GetTile(new Point(55, 8)));
        Assert.Equal(Tile.BrickWall, _map.GetTile(new Point(40, 37)));
        Assert.Equal(Tile.WoodenWall, _map.GetTile(new Point(8, 37)));
        Assert.DoesNotContain(Tile.VoidFloor, _map.Tiles.Cast<Tile>());
    }

    [Fact]
    public void LoadMap_CreatesRickardTheBlacksmithFromItsBlueprint()
    {
        Blacksmith rickard = Assert.Single(InhabitantsOf<Blacksmith>());

        Assert.Equal(RickardId, rickard.Id);
        Assert.Equal("Rickard", rickard.Name);
        Assert.Equal(new Point(48, 42), _map.GetInhabitantPosition(rickard));
        Assert.NotNull(rickard.Conversation);
    }

    [Fact]
    public void LoadMap_CreatesTheSignposts()
    {
        List<Signpost> signposts = InhabitantsOf<Signpost>().ToList();

        Assert.Equal(13, signposts.Count);
        Assert.Equal(13, signposts.Select(x => x.Id).Distinct().Count());
        Assert.Equal(3, signposts.Count(x => x.Message == SignpostMessage.PremisesForRent));
    }

    [Theory]
    [InlineData(50, 36, SignpostMessage.RickardsArmory)]
    [InlineData(50, 32, SignpostMessage.IlvanasApothecary)]
    [InlineData(77, 32, SignpostMessage.ArbolosEmporium)]
    [InlineData(77, 36, SignpostMessage.CrystalysPantry)]
    [InlineData(106, 32, SignpostMessage.VoldosJewellery)]
    [InlineData(103, 36, SignpostMessage.LindernixInn)]
    [InlineData(17, 32, SignpostMessage.BobsGeneralStore)]
    [InlineData(17, 36, SignpostMessage.PremisesForRent)]
    [InlineData(50, 49, SignpostMessage.PremisesForRent)]
    [InlineData(77, 49, SignpostMessage.BankOfLindernix)]
    [InlineData(106, 49, SignpostMessage.PremisesForRent)]
    [InlineData(60, 24, SignpostMessage.LindernixCastle)]
    [InlineData(8, 32, SignpostMessage.WelcomeToLindernix)]
    public void LoadMap_EachSignpostIsInItsPlace(int x, int y, SignpostMessage message)
    {
        Assert.Equal(message, Assert.IsType<Signpost>(_map.GetInhabitantAt(new Point(x, y))).Message);
    }

    [Theory]
    [InlineData(typeof(Blacksmith), "Rickard", 48, 42)]
    [InlineData(typeof(Alchemist), "Ilvana", 48, 27)]
    [InlineData(typeof(MagicMerchant), "Arbolo", 79, 27)]
    [InlineData(typeof(FoodVendor), "Crystalys", 80, 42)]
    [InlineData(typeof(Jeweller), "Voldo", 104, 27)]
    [InlineData(typeof(Innkeeper), "Marla", 105, 42)]
    [InlineData(typeof(Banker), "Aldric", 79, 54)]
    [InlineData(typeof(GeneralTrader), "Bob", 15, 27)]
    public void LoadMap_EachTraderIsBehindItsCounterWithItsStock(Type type, string name, int x, int y)
    {
        Point position = new Point(x, y);
        TileInhabitant inhabitant = _map.GetInhabitantAt(position);

        Assert.IsType(type, inhabitant);
        Assert.Equal(name, ((Character)inhabitant).Name);
        //The banker sells nothing.
        Assert.Equal(type == typeof(Banker), !((Trader)inhabitant).GetItemsForSale().Any());
        Assert.Equal(Tile.Counter, _map.GetTile(position + new Point(-1, 0)));
        Assert.Equal(Tile.Counter, _map.GetTile(position + new Point(1, 0)));
        //It's talked to from the front of the counter.
        Assert.Contains(position + new Point(0, 1), MapAnalysis.WalkingDistances(_map, HeroStartPosition).Keys);
    }

    [Fact]
    public void LoadMap_EachTraderHasItsOwnBuilding()
    {
        HashSet<Point> doors = MapAnalysis.Positions(_map).Where(x => _map.GetTile(x) is Tile.Door or Tile.WoodenDoor).ToHashSet();
        List<HashSet<Point>> rooms = new List<HashSet<Point>>();
        foreach (Point start in _map.Inhabitants.Values.Where(x => x.Object is BaseTrader).Select(x => x.Position))
        {
            HashSet<Point> room = new HashSet<Point> { start };
            Queue<Point> pending = new Queue<Point>(room);
            while (pending.Any())
            {
                foreach (Point next in MapAnalysis.Neighbors(pending.Dequeue()).Where(x => _map.IsWalkable(x) && !doors.Contains(x)))
                {
                    if (room.Add(next))
                        pending.Enqueue(next);
                }
            }
            Assert.InRange(room.Count, 1, 200);
            rooms.Add(room);
        }

        Assert.Equal(8, rooms.Count);
        Assert.Equal(rooms.Sum(x => x.Count), rooms.SelectMany(x => x).Distinct().Count());
    }

    [Fact]
    public void LoadMap_EveryFreeWalkableTileCanBeReachedFromTheHeroStart()
    {
        //The inhabitants of the level and the entrance of the castle are in the way.
        HashSet<Point> blocked = _map.Inhabitants.Values.Select(x => x.Position).Append(CastleEntrancePosition).ToHashSet();
        HashSet<Point> reached = new HashSet<Point> { HeroStartPosition };
        Queue<Point> pending = new Queue<Point>(reached);
        while (pending.Any())
        {
            foreach (Point next in MapAnalysis.Neighbors(pending.Dequeue()).Where(x => _map.IsWalkable(x) && !blocked.Contains(x)))
            {
                if (reached.Add(next))
                    pending.Enqueue(next);
            }
        }

        Assert.DoesNotContain(MapAnalysis.Positions(_map), x => _map.IsWalkable(x) && !blocked.Contains(x) && !reached.Contains(x));
    }

    [Fact]
    public void LoadMap_NoInhabitantIsNextToADoor()
    {
        Assert.DoesNotContain(_map.Inhabitants.Values.SelectMany(x => MapAnalysis.Neighbors(x.Position)),
                              x => !_map.IsOutOfBounds(x) && _map.GetTile(x) is Tile.Door or Tile.WoodenDoor);
    }

    [Fact]
    public void LoadMap_OnlyTheLevelInhabitantsArePlaced()
    {
        Assert.Equal(24, _map.Inhabitants.Count);
        Assert.Empty(_map.ItemContainers);
        Assert.False(_map.IsOccupied(HeroStartPosition));
    }

    [Fact]
    public void LoadMap_EveryInhabitantIsInsideTheMapOnAWalkableTile()
    {
        Assert.All(_map.Inhabitants.Values, x =>
        {
            Assert.False(_map.IsOutOfBounds(x.Position));
            Assert.True(_map.GetTile(x.Position).IsWalkable(), $"{x.Object.GetType().Name} at {x.Position} stands on {_map.GetTile(x.Position)}");
        });
    }

    [Fact]
    public void LoadMap_EveryInhabitantCanBeReachedFromTheHeroStart()
    {
        foreach (Point position in _map.Inhabitants.Values.Select(x => x.Position))
        {
            List<Point> path = _map.FindPath(HeroStartPosition, position);

            Assert.True(path.Count > 0, $"No path from the hero start to {position}");
            Assert.Equal(position, path.Last());
            Assert.True(path.Take(path.Count - 1).All(x => !_map.IsOccupied(x) && _map.GetTile(x).IsWalkable()));
            Assert.True(path.Zip(new[] { HeroStartPosition }.Concat(path), (step, previous) => previous.IsAdjacent(step)).All(x => x));
        }
    }

    [Fact]
    public void LoadMap_LevelWithoutIds_GetsNewIdsEveryLoad()
    {
        TileMap other = new MapLoader().LoadMap(LindernixResource, CreateWorld());

        Assert.Empty(InhabitantsOf<Signpost>().Select(x => x.Id).Intersect(other.Inhabitants.Values.Select(x => x.Object).OfType<Signpost>().Select(x => x.Id)));
        Assert.Equal(RickardId, other.Inhabitants.Values.Select(x => x.Object).OfType<Blacksmith>().Single().Id);
    }

    [Theory]
    [InlineData(99, 39, Tile.Table)]
    [InlineData(100, 39, Tile.Table)]
    [InlineData(110, 39, Tile.Table)]
    [InlineData(111, 39, Tile.Table)]
    [InlineData(114, 43, Tile.Bed)]
    [InlineData(114, 44, Tile.Bed)]
    [InlineData(112, 44, Tile.Bed)]
    [InlineData(97, 38, Tile.Hearth)]
    [InlineData(98, 38, Tile.Water)]
    [InlineData(102, 44, Tile.Barrel)]
    [InlineData(103, 44, Tile.Barrel)]
    [InlineData(75, 51, Tile.Banner)]
    [InlineData(84, 51, Tile.Banner)]
    [InlineData(74, 56, Tile.Safe)]
    public void LoadMap_HasTheFurnitureOfTheInnAndTheBank(int x, int y, Tile tile)
    {
        Assert.Equal(tile, _map.GetTile(new Point(x, y)));
    }

    [Fact]
    public void LoadMap_PlacesTheServicesOfTheCity()
    {
        Assert.Equal(new Point(63, 28), _map.GetInhabitantPosition(Assert.Single(InhabitantsOf<MapBoard>())));
        Assert.Equal(new Point(84, 56), _map.GetInhabitantPosition(Assert.Single(InhabitantsOf<BankVault>())));
        TownCrier tobias = Assert.Single(InhabitantsOf<TownCrier>());
        Assert.Equal("Tobias", tobias.Name);
        Assert.Equal(new Point(63, 38), _map.GetInhabitantPosition(tobias));
    }

    [Fact]
    public void LoadMap_UnknownResource_Throws()
    {
        Assert.ThrowsAny<Exception>(() => new MapLoader().LoadMap("ConsoleRoguelike.Demo.Files.Ogmo.Levels.Missing.json", CreateWorld()));
    }
}
