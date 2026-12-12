using ConsoleRoguelike.Demo.Trading;
using ConsoleRoguelike.Demo.Worlds.MapBuilding;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Tests.Worlds.MapBuilding;

/// <summary>
/// Loads the real embedded Lindernix level with the real Demo blueprints.
/// </summary>
public class MapLoaderTests
{
    private const string LindernixResource = "ConsoleRoguelike.Demo.Files.Ogmo.Levels.Lindernix.json";
    private static readonly Guid RickardId = new Guid("4aeaf7a4-3399-4762-bb89-84d878259039");
    private static readonly Point HeroStartPosition = new Point(5, 32);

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
                                                         });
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
    public void LoadMap_EmptyCellsBecomeVoidFloor()
    {
        Assert.Equal(Tile.VoidFloor, _map.GetTile(HeroStartPosition));
    }

    [Fact]
    public void LoadMap_CreatesRickardTheBlacksmithFromItsBlueprint()
    {
        Blacksmith rickard = Assert.Single(InhabitantsOf<Blacksmith>());

        Assert.Equal(RickardId, rickard.Id);
        Assert.Equal("Rickard", rickard.Name);
        Assert.Equal(new Point(17, 26), _map.GetInhabitantPosition(rickard));
        Assert.NotNull(rickard.Conversation);
    }

    [Fact]
    public void LoadMap_CreatesSevenWeaponRacksOwnedByRickard()
    {
        Blacksmith rickard = Assert.Single(InhabitantsOf<Blacksmith>());
        List<WeaponRack> racks = InhabitantsOf<WeaponRack>().ToList();
        rickard.AlterGold(123, new EventBag());

        Assert.Equal(7, racks.Count);
        Assert.All(racks, x => Assert.Equal(rickard.Gold, x.Gold));
        Assert.All(racks, x => Assert.True(x.CanBeAttacked()));
        Assert.Equal(7, racks.Select(x => x.Id).Distinct().Count());
    }

    [Fact]
    public void LoadMap_CreatesTheSignposts()
    {
        List<Signpost> signposts = InhabitantsOf<Signpost>().ToList();

        Assert.Equal(4, signposts.Count);
        Assert.All(signposts, x => Assert.Equal(SignpostMessage.RickardsArmory, x.Message));
        Assert.Equal(4, signposts.Select(x => x.Id).Distinct().Count());
    }

    [Fact]
    public void LoadMap_OnlyTheLevelInhabitantsArePlaced()
    {
        Assert.Equal(12, _map.Inhabitants.Count);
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

        Assert.Empty(InhabitantsOf<WeaponRack>().Select(x => x.Id).Intersect(other.Inhabitants.Values.Select(x => x.Object).OfType<WeaponRack>().Select(x => x.Id)));
        Assert.Equal(RickardId, other.Inhabitants.Values.Select(x => x.Object).OfType<Blacksmith>().Single().Id);
    }

    [Fact]
    public void LoadMap_UnknownResource_Throws()
    {
        Assert.ThrowsAny<Exception>(() => new MapLoader().LoadMap("ConsoleRoguelike.Demo.Files.Ogmo.Levels.Missing.json", CreateWorld()));
    }
}
