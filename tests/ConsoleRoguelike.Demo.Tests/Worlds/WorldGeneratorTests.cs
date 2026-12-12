using ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.BlueMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.Demo.Trading;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Engine;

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
        Assert.IsType<GuardBlueprint>(_world.Properties.HumanoidBlueprints[typeof(Guard)]);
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
    public void Generate_TheHeroStartsWithTheShortSwordEquippedAndItsBonuses()
    {
        ShortSword shortSword = Assert.Single(_world.Hero.GetItems().OfType<ShortSword>());

        Assert.Same(shortSword, _world.Hero.GetEquipment(BodyPart.MainHand));
        Assert.Equal(7, _world.Hero.VisionRange);
        Assert.Equal(99, _world.Hero.GetResourceMaxValue(CharacterResource.Sp));
        Assert.Equal(45, _world.Hero.GetMeleeAttacksCost());
        Attack attack = Assert.Single(_world.Hero.GetMeleeAttacks(null));
        Assert.InRange(attack.Damage, 15, 25);
        Assert.NotEmpty(attack.OnHitEffects);
        Assert.All(Enum.GetValues<BodyPart>().Where(x => x is not BodyPart.MainHand), x => Assert.Null(_world.Hero.GetEquipment(x)));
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
    }

    [Fact]
    public void Generate_PopulatesEveryMap()
    {
        foreach (TileMap map in GetEveryMap(_world))
        {
            List<Type> characterTypes = map.Inhabitants.Values.Select(x => x.Object).OfType<Character>().Select(x => x.GetType()).Distinct().OrderBy(x => x.Name).ToList();
            Tile[] tiles = map.Tiles.Cast<Tile>().ToArray();

            if (map == _world.CurrentMap)
                Assert.Equal(new[] { typeof(Blacksmith), typeof(Guard), typeof(Hero) }, characterTypes);
            else if (tiles.Contains(Tile.ForestFloor))
                Assert.Equal(new[] { typeof(Bandit), typeof(Bunny), typeof(Wolf) }, characterTypes);
            else if (tiles.Contains(Tile.CavernFloor))
                Assert.Equal(new[] { typeof(GiantRat), typeof(Wolf) }, characterTypes);
            else
                Assert.Equal(new[] { typeof(Guard) }, characterTypes);
        }
    }

    [Fact]
    public void Generate_ManyRoundsOnEveryMap_NobodyChoosesAnInvalidAction()
    {
        GameEngine engine = new GameEngine(_world);
        List<CharacterAction> invalidActions = new List<CharacterAction>();
        engine.OnInvalidActionResult += (action, _) => invalidActions.Add(action);
        //Nobody attacks the hero, so the game doesn't end before all the rounds are played.
        _world.Hero.RemoveFaction(CharacterFaction.Citizen);
        _world.Hero.AddFaction(CharacterFaction.Wilderness);

        foreach (TileMap map in GetEveryMap(_world))
        {
            if (map != _world.CurrentMap)
                _world.ChangeMap(map, MapAnalysis.Neighbors(map.Transitions.Keys.First()).First(map.IsWalkable));

            int firstRound = _world.CurrentRound;
            EventBag eventBag = new EventBag();
            _world.Hero.AlterResourceCurrentValue(CharacterResource.Food, 100, eventBag);
            for (int i = 0; i < 150; i++)
            {
                _world.Hero.SetNextAction(new PassAction());
                engine.Next(eventBag);
            }

            Assert.InRange(_world.CurrentRound - firstRound, 149, 150);
            Assert.NotEmpty(eventBag.Events.OfType<CharacterWalkedEvent>());
        }

        Assert.Empty(invalidActions);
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
