using ConsoleRoguelike.Demo.Characters.Blueprints;
using ConsoleRoguelike.Demo.Inhabitants.Resources;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.Engine;

namespace ConsoleRoguelike.Demo.Tests.Worlds;

public class DailyWorldUpdateTests
{
    [Fact]
    public void ClosingAndDailyUpdateEvictVisitorsReplaceStockAndReplenishInactiveMaps()
    {
        World world = new WorldGenerator().Generate(new List<string> { "Ana", "Bo" });
        TileMap city = world.CurrentMap;
        PlayerCharacter hero = world.Players[0];
        PlayerCharacter other = world.Players[1];
        Blacksmith trader = city.Inhabitants.Values.Select(x => x.Object).OfType<Blacksmith>().Single();
        Premises shop = city.Premises.Single(x => x.Owner == trader.Id);
        Premises inn = city.Premises.Single(x => x.AlwaysOpen);
        Point visitor = shop.Interior.First(x => city.IsWalkable(x) && !city.IsOccupied(x));
        city.MoveInhabitant(hero, visitor);
        city.MoveInhabitant(other, shop.Doors.First(x => !city.IsOccupied(x)));
        Point proprietor = city.GetInhabitantPosition(trader);
        List<Item> oldStock = trader.GetItemsForSale();
        var originalEquipment = trader.GetItems().Except(oldStock).ToList();
        trader.AlterGold(-trader.Gold, new EventBag());

        TileMap forest = world.GetMaps().First(x => x.PopulationRules.Any(rule => rule.CharacterType.EndsWith(".Bandit")));
        List<Tree> trees = forest.Inhabitants.Values.Select(x => x.Object).OfType<Tree>().ToList();
        Tree depletedTree = trees.First();
        Point depletedSite = forest.GetInhabitantPosition(depletedTree);
        forest.RemoveInhabitant(depletedTree);
        forest.DepletedResources.Add(new DepletedResource(typeof(Tree).FullName, depletedSite));
        List<Wolf> wolves = forest.Inhabitants.Values.Select(x => x.Object).OfType<Wolf>().ToList();
        Point spawnPosition = forest.GetInhabitantPosition(wolves[0]);
        foreach (Wolf wolf in wolves)
            forest.RemoveInhabitant(wolf);
        Wolf summoned = new(Guid.NewGuid());
        forest.AddInhabitant(summoned, spawnPosition);

        EventBag events = new();
        world.AdvanceRounds(11 * WorldClock.RoundsPerHour, events);
        Assert.Equal("19:00", world.Clock);
        Assert.Contains(events.Events.OfType<ShopClosingSoonEvent>(), x => x.Player == hero);
        Assert.Contains(events.Events.OfType<ShopClosingSoonEvent>(), x => x.Player == other);
        world.AdvanceRounds(WorldClock.RoundsPerHour, events);
        Assert.Equal("20:00", world.Clock);
        Assert.False(shop.Contains(city.GetInhabitantPosition(hero)));
        Assert.False(shop.Contains(city.GetInhabitantPosition(other)));
        Assert.NotEqual(city.GetInhabitantPosition(hero), city.GetInhabitantPosition(other));
        Assert.Equal(proprietor, city.GetInhabitantPosition(trader));
        Assert.All(city.Premises.Where(x => !x.AlwaysOpen).SelectMany(x => x.Doors), door => Assert.False(city.IsWalkable(door)));
        Assert.Empty(city.FindPath(shop.Exterior[0], visitor));
        Assert.All(inn.Doors, door => Assert.True(city.IsWalkable(door)));
        Assert.True(trader.RefusesService(hero, world));

        world.AdvanceRounds(10 * WorldClock.RoundsPerHour, events);
        Assert.Equal("06:00", world.Clock);
        Assert.All(shop.Doors, door => Assert.True(city.IsWalkable(door)));
        Assert.False(trader.RefusesService(hero, world));
        Assert.Empty(trader.GetItemsForSale().Intersect(oldStock));
        Assert.All(originalEquipment, item => Assert.Contains(item, trader.GetItems()));
        Assert.Equal(((BaseTraderBlueprint)world.Properties.HumanoidBlueprints[typeof(Blacksmith)]).GoldReserve, trader.Gold);
        Assert.InRange(forest.Inhabitants.Values.Select(x => x.Object).OfType<Wolf>().Count(x => x.NaturalHomeMap == forest.Id), 4, 6);
        Assert.True(forest.InhabitantExists(summoned));
        Assert.Contains(forest, events.AffectedMaps);
        Assert.Empty(forest.DepletedResources);
        List<Tree> regeneratedTrees = forest.Inhabitants.Values.Select(x => x.Object).OfType<Tree>().ToList();
        Assert.Equal(trees.Count, regeneratedTrees.Count);
        Tree regenerated = Assert.Single(regeneratedTrees.Except(trees));
        Assert.NotEqual(depletedSite, forest.GetInhabitantPosition(regenerated));

        List<Item> nextStock = trader.GetItemsForSale();
        world.ChangeMap(forest, forest.GetNearestFreePosition(spawnPosition), hero);
        foreach (Wolf wolf in forest.Inhabitants.Values.Select(x => x.Object).OfType<Wolf>().Where(x => x != summoned).ToList())
            world.RemoveCharacter(wolf);
        world.AdvanceRounds(24 * WorldClock.RoundsPerHour, new EventBag());
        Assert.Single(forest.Inhabitants.Values.Select(x => x.Object).OfType<Wolf>());
        Assert.Empty(trader.GetItemsForSale().Intersect(nextStock));
    }

    [Theory]
    [InlineData(TimeMode.TurnBased)]
    [InlineData(TimeMode.Continuous)]
    public void PartyRestRejectsMissingAndPoorMembersAndWakesWithoutPlayingExtraTurns(TimeMode mode)
    {
        World world = new WorldGenerator().Generate(new List<string> { "Ana", "Bo" });
        TileMap map = world.CurrentMap;
        Innkeeper innkeeper = map.Inhabitants.Values.Select(x => x.Object).OfType<Innkeeper>().Single();
        Premises inn = map.Premises.Single(x => x.AlwaysOpen);
        PlayerCharacter first = world.Players[0];
        PlayerCharacter second = world.Players[1];
        map.MoveInhabitant(first, inn.Interior.First(x => !map.IsOccupied(x)));
        RestAction rest = new(innkeeper, 4);
        Assert.IsType<PartyMemberOutsideInnResult>(rest.Validate(first, world));
        map.MoveInhabitant(second, inn.Interior.First(x => !map.IsOccupied(x)));
        second.AlterGold(-second.Gold, new EventBag());
        Assert.IsType<PartyMemberCannotPayRestResult>(rest.Validate(first, world));
        second.AlterGold(12, new EventBag());
        foreach (PlayerCharacter player in world.Players)
        {
            player.AlterResourceCurrentValue(CharacterResource.Hp, -80, new EventBag());
            player.AlterResourceCurrentValue(CharacterResource.Food, -100, new EventBag());
        }
        Dictionary<Guid, int> hpBeforeRest = world.Players.ToDictionary(x => x.Id, x => x.GetResourceCurrentValue(CharacterResource.Hp));
        world.SetTimeMode(mode);
        world.MovePlayersFirst();
        GameEngine engine = new(world);
        first.SetNextAction(rest);
        EventBag events = new();
        if (mode == TimeMode.Continuous)
            engine.Tick(events);
        else
            engine.Next(events);

        Assert.Equal(4 * WorldClock.RoundsPerHour, world.CurrentRound);
        Assert.Equal("12:00", world.Clock);
        Assert.All(world.Players, x => Assert.Equal(hpBeforeRest[x.Id] + (int)Math.Ceiling(x.GetResourceMaxValue(CharacterResource.Hp) / 2.0), x.GetResourceCurrentValue(CharacterResource.Hp)));
        Assert.All(world.Players, x => Assert.Equal(0, x.GetResourceCurrentValue(CharacterResource.Food)));
        Assert.Equal(488, first.Gold);
        Assert.Equal(0, second.Gold);
        Assert.Equal(TimeMode.TurnBased, world.TimeMode);
        Assert.Same(first, world.CurrentCharacter());
        Assert.Equal(2, events.Events.OfType<CharacterRestedEvent>().Count());
    }
}
