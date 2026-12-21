using ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.BlueMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Engine;

namespace ConsoleRoguelike.Demo.Tests.Worlds;

/// <summary>
/// Generates the real game world (the embedded Lindernix level, every Demo registry and the hero's starting kit).
/// </summary>
public class WorldGeneratorTests
{
    private static readonly Point HeroStartPosition = new Point(8, 34);

    private readonly World _world = new WorldGenerator().Generate();

    [Fact]
    public void Generate_CreatesTheHeroWithItsStartingGoldAndKit()
    {
        Hero hero = Assert.IsType<Hero>(_world.Players[0]);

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
        ShortSword shortSword = Assert.Single(_world.Players[0].GetItems().OfType<ShortSword>());
        List<LongSword> longSwords = _world.Players[0].GetItems().OfType<LongSword>().ToList();

        Assert.NotEmpty(shortSword.CharacterMutators);
        Assert.NotEmpty(shortSword.OnHitEffects);
        Assert.IsType<ScoutingEnchantment>(shortSword.Enchantment);
        Assert.Contains(longSwords, x => x.Enchantment is ArcanistEnchantment);
        Assert.Contains(longSwords, x => x.Enchantment is GildedEnchantment);
    }

    [Fact]
    public void Generate_PlacesTheHeroOnAFreeWalkableTile()
    {
        Assert.Equal(HeroStartPosition, _world.CurrentMap.GetInhabitantPosition(_world.Players[0]));
        Assert.True(_world.CurrentMap.GetTile(HeroStartPosition).IsWalkable());
    }

    [Fact]
    public void Generate_SeveralPlayers_CreatesOneHeroPerNameNextToEachOther()
    {
        World world = new WorldGenerator().Generate(new List<string> { "Ana", "Bo", "Cid" });

        Assert.Equal(new[] { "Ana", "Bo", "Cid" }, world.Players.Select(x => x.Name));
        Assert.All(world.Players, x => Assert.IsType<Hero>(x));
        Assert.All(world.Players, x => Assert.Equal(500, x.Gold));
        Assert.Equal(3, world.Players.SelectMany(x => x.GetItems().OfType<ShortSword>()).Distinct().Count());
        Assert.Equal(HeroStartPosition, world.CurrentMap.GetInhabitantPosition(world.Players[0]));
        Assert.All(world.Players, x => Assert.InRange(ConsoleRoguelike.Shared.PointExtensions.Distance(world.CurrentMap.GetInhabitantPosition(x), HeroStartPosition), 0, 2));
    }

    [Fact]
    public void Generate_WithoutPlayers_Throws()
    {
        Assert.Throws<ArgumentException>(() => new WorldGenerator().Generate(new List<string>()));
        Assert.Throws<ArgumentException>(() => new WorldGenerator().Generate(null));
    }

    [Fact]
    public void Generate_LoadsTheLindernixMap()
    {
        Assert.Equal(128, _world.CurrentMap.Width);
        Assert.Equal(64, _world.CurrentMap.Height);
        Assert.Single(_world.CurrentMap.Inhabitants.Values, x => x.Object is Blacksmith);
        Assert.Equal(8, _world.CurrentMap.Inhabitants.Values.Count(x => x.Object is BaseTrader));
        Assert.Equal(13, _world.CurrentMap.Inhabitants.Values.Count(x => x.Object is Signpost));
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
        Assert.Contains(_world.Players[0], charactersInTurnOrder);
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
        Assert.IsType<AlchemistBlueprint>(_world.Properties.HumanoidBlueprints[typeof(Alchemist)]);
        Assert.IsType<MagicMerchantBlueprint>(_world.Properties.HumanoidBlueprints[typeof(MagicMerchant)]);
        Assert.IsType<FoodVendorBlueprint>(_world.Properties.HumanoidBlueprints[typeof(FoodVendor)]);
        Assert.IsType<JewellerBlueprint>(_world.Properties.HumanoidBlueprints[typeof(Jeweller)]);
        Assert.IsType<PatrolGuardBlueprint>(_world.Properties.HumanoidBlueprints[typeof(PatrolGuard)]);
        Assert.IsType<SentryGuardBlueprint>(_world.Properties.HumanoidBlueprints[typeof(SentryGuard)]);
        Assert.IsType<FemaleCitizenBlueprint>(_world.Properties.HumanoidBlueprints[typeof(FemaleCitizen)]);
        Assert.IsType<InnkeeperBlueprint>(_world.Properties.HumanoidBlueprints[typeof(Innkeeper)]);
        Assert.IsType<BankerBlueprint>(_world.Properties.HumanoidBlueprints[typeof(Banker)]);
        Assert.IsType<TownCrierBlueprint>(_world.Properties.HumanoidBlueprints[typeof(TownCrier)]);
    }

    [Fact]
    public void Generate_TwoWorlds_AreIndependent()
    {
        World other = new WorldGenerator().Generate();

        Assert.NotSame(_world.Players[0], other.Players[0]);
        Assert.NotEqual(_world.Players[0].Id, other.Players[0].Id);
        Assert.NotSame(_world.CurrentMap, other.CurrentMap);
    }

    [Fact]
    public void Generate_TheHeroStartsWithTheShortSwordEquippedAndItsBonuses()
    {
        ShortSword shortSword = Assert.Single(_world.Players[0].GetItems().OfType<ShortSword>());

        Assert.Same(shortSword, _world.Players[0].GetEquipment(BodyPart.MainHand));
        Assert.Equal(6, _world.Players[0].VisionRange);
        Assert.Equal(3.5f, _world.Players[0].GetStat(CharacterStat.Dodge));
        Attack attack = Assert.Single(_world.Players[0].GetMeleeAttacks(null));
        Assert.InRange(attack.Damage, 22, 45);
        Assert.NotEmpty(attack.OnHitEffects);
        Assert.All(Enum.GetValues<BodyPart>().Where(x => x is not BodyPart.MainHand), x => Assert.Null(_world.Players[0].GetEquipment(x)));
    }

    private static readonly Point CastleEntrancePosition = new Point(63, 8);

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
        //The castle, and the city, whose keep and shops have it too. Counted, as xUnit crashes when it has to print a map.
        Assert.Equal(2, maps.Count(x => x.Tiles.Cast<Tile>().Contains(Tile.TiledFloor)));
    }

    [Fact]
    public void Generate_PopulatesEveryMap()
    {
        foreach (TileMap map in GetEveryMap(_world))
        {
            List<Type> characterTypes = map.Inhabitants.Values.Select(x => x.Object).OfType<Character>().Select(x => x.GetType()).Distinct().OrderBy(x => x.Name).ToList();
            Tile[] tiles = map.Tiles.Cast<Tile>().ToArray();

            if (map == _world.CurrentMap)
                {
                Assert.Subset(new HashSet<Type>(characterTypes), new HashSet<Type> { typeof(Alchemist), typeof(Blacksmith), typeof(FoodVendor), typeof(Hero), typeof(Jeweller), typeof(MagicMerchant), typeof(PatrolGuard), typeof(SentryGuard), typeof(Innkeeper), typeof(Banker), typeof(TownCrier), typeof(GeneralTrader) });
                Assert.DoesNotContain(typeof(Guard), characterTypes);
                Assert.Contains(characterTypes, x => x == typeof(Citizen) || x == typeof(FemaleCitizen));
            }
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
        engine.OnInvalidActionResult += (_, action, _) => invalidActions.Add(action);
        //Nobody attacks the hero, so the game doesn't end before all the rounds are played.
        _world.Players[0].RemoveFaction(CharacterFaction.Player);
        _world.Players[0].AddFaction(CharacterFaction.Wilderness);

        foreach (TileMap map in GetEveryMap(_world))
        {
            if (map != _world.CurrentMap)
                _world.ChangeMap(map, MapAnalysis.Neighbors(map.Transitions.Keys.First()).First(x => map.IsWalkable(x) && !map.IsOccupied(x)), _world.Players[0]);

            int firstRound = _world.CurrentRound;
            EventBag eventBag = new EventBag();
            _world.Players[0].AlterResourceCurrentValue(CharacterResource.Food, 100, eventBag);
            for (int i = 0; i < 150; i++)
            {
                _world.Players[0].SetNextAction(new PassAction());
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
                Point origin = MapAnalysis.Neighbors(position).First(x => map.IsWalkable(x) && !map.IsOccupied(x) && map.GetTransitionAt(x) is null);
                _world.ChangeMap(map, origin, _world.Players[0]);

                new WalkAction(position - origin).Perform(_world.Players[0], _world, new EventBag());

                TileMap destination = _world.CurrentMap;
                Point arrival = destination.GetInhabitantPosition(_world.Players[0]);
                Assert.Equal(transition.DestinationMap.Id, destination.Id);

                Point wayBack = MapAnalysis.Neighbors(arrival).Single(x => destination.GetTransitionAt(x)?.DestinationMap == map);
                new WalkAction(wayBack - arrival).Perform(_world.Players[0], _world, new EventBag());

                Assert.Equal(map.Id, _world.CurrentMap.Id);
                Assert.Contains(map.GetInhabitantPosition(_world.Players[0]), MapAnalysis.Neighbors(position));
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
            List<Point> edge = MapAnalysis.Positions(map).Where(x => map.IsOutOfBounds(x + border.GetDirection())).ToList();
            List<Point> positions = edge.Where(x => !IsCorner(x, map) && map.GetTile(x) != Tile.Water).ToList();
            int riverTiles = edge.Count(x => map.GetTile(x) == Tile.Water);

            Assert.Equal(border is MapBorder.North or MapBorder.South ? 4 : 0, riverTiles);
            Assert.All(edge.Where(x => map.GetTile(x) == Tile.Water), x => Assert.Null(map.GetBorderTransition(x, border)));
            Assert.Equal(edge.Count - 2 - riverTiles, positions.Count(x => map.GetBorderTransition(x, border)?.DestinationMap == map.BorderingMaps[border]));
            Assert.All(positions, x => Assert.Contains(x, distances.Keys));
        });
    }

    private static bool IsCorner(Point position, TileMap map)
    {
        return (position.X == 0 || position.X == map.Width - 1) && (position.Y == 0 || position.Y == map.Height - 1);
    }
}
