using ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.BlueMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.Demo.Trading;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters.Bodies;

namespace ConsoleRoguelike.Demo.Tests.Worlds;

/// <summary>
/// Generates the real game world (the embedded Lindernix level, every Demo registry and the hero's starting kit).
/// </summary>
public class WorldGeneratorTests
{
    private static readonly Point HeroStartPosition = new Point(5, 32);

    private readonly World _world = new WorldGenerator().Generate();

    [Fact]
    public void Generate_CreatesTheHeroWithItsStartingGoldAndKit()
    {
        Hero hero = Assert.IsType<Hero>(_world.Hero);

        Assert.Equal("Potamia", hero.Name);
        Assert.Equal(500, hero.Gold);
        Assert.Contains(hero.GetItems(), x => x is ShortSword);
        Assert.Equal(2, hero.GetItems().Count(x => x is LongSword));
        Assert.Contains(hero.GetItems(), x => x is SparkWand);
        Assert.Contains(hero.GetItems(), x => x is Apple);
    }

    [Fact]
    public void Generate_StartingSwordsHaveTheirBonusesAndEnchantments()
    {
        ShortSword shortSword = Assert.Single(_world.Hero.GetItems().OfType<ShortSword>());
        List<LongSword> longSwords = _world.Hero.GetItems().OfType<LongSword>().ToList();

        Assert.NotEmpty(shortSword.CharacterMutators);
        Assert.NotEmpty(shortSword.OnHitEffects);
        Assert.IsType<ScoutingEnchantment>(shortSword.Enchantment);
        Assert.Contains(longSwords, x => x.Enchantment is ArcanistEnchantment);
        Assert.Contains(longSwords, x => x.Enchantment is GildedEnchantment);
    }

    [Fact]
    public void Generate_PlacesTheHeroOnAFreeWalkableTile()
    {
        Assert.Equal(HeroStartPosition, _world.CurrentMap.GetInhabitantPosition(_world.Hero));
        Assert.True(_world.CurrentMap.GetTile(HeroStartPosition).IsWalkable());
    }

    [Fact]
    public void Generate_LoadsTheLindernixMap()
    {
        Assert.Equal(128, _world.CurrentMap.Width);
        Assert.Equal(64, _world.CurrentMap.Height);
        Assert.Single(_world.CurrentMap.Inhabitants.Values, x => x.Object is Blacksmith);
        Assert.Equal(7, _world.CurrentMap.Inhabitants.Values.Count(x => x.Object is WeaponRack));
        Assert.Equal(4, _world.CurrentMap.Inhabitants.Values.Count(x => x.Object is Signpost));
    }

    [Fact]
    public void Generate_QueuesEveryCharacterForTurns()
    {
        HashSet<Character> charactersInTurnOrder = new HashSet<Character>();
        for (int i = 0; i < _world.CurrentMap.Inhabitants.Count; i++)
        {
            charactersInTurnOrder.Add(_world.CurrentCharacter());
            _world.AdvanceTurn();
        }

        Assert.Equal(_world.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Character>().ToHashSet(), charactersInTurnOrder);
        Assert.Contains(_world.Hero, charactersInTurnOrder);
    }

    [Fact]
    public void Generate_RegistersEveryDemoAbility()
    {
        HashSet<Type> abilityTypes = _world.Properties.CharacterAbilities.GetAllAbilities().Select(x => x.GetType()).ToHashSet();

        Assert.Superset(new HashSet<Type> { typeof(SparkAbility), typeof(RottingFeastAbility), typeof(MysticAugmentAbility), typeof(BerrycraftAbility) }, abilityTypes);
    }

    [Fact]
    public void Generate_RegistersEveryDemoEnchantment()
    {
        HashSet<Type> enchantmentTypes = _world.Properties.ItemEnchantments.Enchantments.Select(x => x.GetType()).ToHashSet();

        Assert.Superset(new HashSet<Type> { typeof(ArcanistEnchantment), typeof(GildedEnchantment), typeof(WardingEnchantment), typeof(ArchmageEnchantment), typeof(ScoutingEnchantment) }, enchantmentTypes);
    }

    [Fact]
    public void Generate_RegistersEveryConcreteDemoItemType()
    {
        IEnumerable<Type> demoItemTypes = typeof(Hero).Assembly.GetTypes().Where(x => typeof(Item).IsAssignableFrom(x) && !x.IsAbstract && !x.IsInterface);

        Assert.Superset(demoItemTypes.ToHashSet(), _world.Properties.ItemTypes.ToHashSet());
        Assert.All(_world.Properties.ItemTypes, x => Assert.False(x.IsAbstract || x.IsInterface));
    }

    [Fact]
    public void Generate_RegistersABlueprintForEveryDemoHumanoid()
    {
        Assert.IsType<BanditBlueprint>(_world.Properties.HumanoidBlueprints[typeof(Bandit)]);
        Assert.IsType<BlacksmithBlueprint>(_world.Properties.HumanoidBlueprints[typeof(Blacksmith)]);
        Assert.IsType<CitizenBlueprint>(_world.Properties.HumanoidBlueprints[typeof(Citizen)]);
    }

    [Fact]
    public void Generate_TwoWorlds_AreIndependent()
    {
        World other = new WorldGenerator().Generate();

        Assert.NotSame(_world.Hero, other.Hero);
        Assert.NotEqual(_world.Hero.Id, other.Hero.Id);
        Assert.NotSame(_world.CurrentMap, other.CurrentMap);
    }

    [Fact]
    public void Generate_StartingEquipmentCanBeWornWithoutSlotClashes()
    {
        Hero hero = Assert.IsType<Hero>(_world.Hero);
        EventBag eventBag = new EventBag();
        ShortSword shortSword = hero.GetItems().OfType<ShortSword>().Single();

        hero.EquipItem(shortSword, BodyPart.MainHand, eventBag);

        Assert.Same(shortSword, hero.GetEquipment(BodyPart.MainHand));
    }

    private static readonly Point CastleEntrancePosition = new Point(121, 29);

    private static List<TileMap> GetEveryMap(World world)
    {
        List<TileMap> maps = new List<TileMap> { world.CurrentMap };
        for (int i = 0; i < maps.Count; i++)
        {
            maps.AddRange(maps[i].Transitions.Values.Select(x => x.DestinationMap).Concat(maps[i].BorderingMaps.Values).Distinct().Except(maps).ToList());
        }
        return maps;
    }

    [Fact]
    public void Generate_CreatesTheForestsTheirCavernsAndTheCastle()
    {
        List<TileMap> maps = GetEveryMap(_world);

        Assert.Equal(18, maps.Count);
        Assert.All(maps, x => Assert.Equal((128, 64), (x.Width, x.Height)));
        Assert.Equal(8, maps.Count(x => x.Tiles.Cast<Tile>().Contains(Tile.ForestFloor)));
        Assert.Equal(8, maps.Count(x => x.Tiles.Cast<Tile>().Contains(Tile.CavernFloor)));
        Assert.Single(maps, x => x.Tiles.Cast<Tile>().Contains(Tile.TiledFloor));
        Assert.All(maps.Skip(1), x => Assert.Empty(x.Inhabitants));
    }

    [Fact]
    public void Generate_LindernixOnlyHasTheCastleEntranceWhichCanBeReached()
    {
        TileMap map = _world.CurrentMap;

        Assert.Equal(CastleEntrancePosition, Assert.Single(map.Transitions).Key);
        Assert.Equal(Tile.CastleEntrance, map.GetTile(CastleEntrancePosition));
        Assert.Contains(CastleEntrancePosition, MapAnalysis.WalkingDistances(map, HeroStartPosition).Keys);
        Assert.DoesNotContain(map.Tiles.Cast<Tile>(), x => x is Tile.Passage or Tile.ForestEntrance or Tile.CavernEntrance);
    }

    [Fact]
    public void Generate_EveryTransitionCanBeTakenBackAndForth()
    {
        foreach (TileMap map in GetEveryMap(_world))
        {
            foreach ((Point position, MapTransition transition) in map.Transitions)
            {
                Point origin = MapAnalysis.Neighbors(position).First(x => map.IsWalkable(x) && map.GetTransitionAt(x) is null);
                _world.ChangeMap(map, origin);

                new WalkAction(position - origin).Perform(_world.Hero, _world, new EventBag());

                TileMap destination = _world.CurrentMap;
                Point arrival = destination.GetInhabitantPosition(_world.Hero);
                Assert.Same(transition.DestinationMap, destination);

                Point wayBack = MapAnalysis.Neighbors(arrival).Single(x => destination.GetTransitionAt(x)?.DestinationMap == map);
                new WalkAction(wayBack - arrival).Perform(_world.Hero, _world, new EventBag());

                Assert.Same(map, _world.CurrentMap);
                Assert.Contains(map.GetInhabitantPosition(_world.Hero), MapAnalysis.Neighbors(position));
            }
        }
    }

    [Fact]
    public void Generate_EveryBorderTileOfLindernixExceptTheCornersLeadsToAForest()
    {
        TileMap map = _world.CurrentMap;
        Dictionary<Point, int> distances = MapAnalysis.WalkingDistances(map, HeroStartPosition);

        Assert.All(Enum.GetValues<MapBorder>(), border =>
        {
            List<Point> positions = MapAnalysis.Positions(map).Where(x => map.IsOutOfBounds(x + border.GetDirection())).ToList();

            Assert.Equal(positions.Count - 2, positions.Count(x => map.GetBorderTransition(x, border)?.DestinationMap == map.BorderingMaps[border]));
            Assert.All(positions, x => Assert.Contains(x, distances.Keys));
        });
    }
}
