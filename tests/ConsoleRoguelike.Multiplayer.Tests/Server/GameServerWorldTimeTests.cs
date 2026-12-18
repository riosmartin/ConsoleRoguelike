using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.Multiplayer.Client;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

public class GameServerWorldTimeTests
{
    [Fact]
    public async Task DawnRestocksTheCityWhileThePartyIsAwayAndSynchronizesInactiveInventory()
    {
        await using GameTestHost host = new(names =>
        {
            World world = new WorldGenerator().Generate(names);
            TileMap forest = world.GetMaps().First(x => x.NameId == "north-forest");
            Point arrival = forest.Inhabitants.Values.First(x => x.Object is Wolf).Position;
            world.ChangeMap(forest, forest.GetNearestFreePosition(arrival), world.Players[0]);
            world.AdvanceRounds(22 * WorldClock.RoundsPerHour - 1, new EventBag());
            return world;
        }, timeMode: TimeMode.Continuous);

        GameClient[] clients = (await host.StartGameAsync("Ana", "Bo")).ToArray();
        TileMap city = clients[0].World.GetMaps().Single(x => x.NameId == "lindernix");
        Blacksmith trader = city.Inhabitants.Values.Select(x => x.Object).OfType<Blacksmith>().Single();
        List<Guid> stock = trader.GetItemsForSale().Select(x => x.Id).ToList();
        Assert.Equal("05:59", clients[0].World.Clock);

        await host.TickAsync(clients);
        Assert.All(clients, client =>
        {
            Assert.Equal("06:00", client.World.Clock);
            TileMap remoteCity = client.World.GetMaps().Single(x => x.NameId == "lindernix");
            Blacksmith remoteTrader = remoteCity.Inhabitants.Values.Select(x => x.Object).OfType<Blacksmith>().Single();
            Assert.Empty(remoteTrader.GetItemsForSale().Select(x => x.Id).Intersect(stock));
            Assert.All(remoteCity.Premises.SelectMany(x => x.Doors), point => Assert.True(remoteCity.IsWalkable(point)));
        });
        await host.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task GuestRestSynchronizesTheWholeDailyUpdateAndWakesInTurnBasedTime()
    {
        await using GameTestHost host = new(names =>
        {
            World world = new WorldGenerator().Generate(names);
            TileMap map = world.CurrentMap;
            Premises inn = map.Premises.Single(x => x.AlwaysOpen);
            foreach (PlayerCharacter player in world.Players)
                map.MoveInhabitant(player, inn.Interior.First(x => !map.IsOccupied(x)));
            world.AdvanceRounds(20 * WorldClock.RoundsPerHour, new EventBag());
            TileMap forest = world.GetMaps().First(x => x.PopulationRules.Any(rule => rule.CharacterType.EndsWith(".Bandit")));
            foreach (Wolf wolf in forest.Inhabitants.Values.Select(x => x.Object).OfType<Wolf>().ToList())
                forest.RemoveInhabitant(wolf);
            return world;
        }, timeMode: TimeMode.Continuous);

        GameClient[] clients = (await host.StartGameAsync("Ana", "Bo")).ToArray();
        GameClient guest = clients[1];
        Innkeeper keeper = guest.World.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Innkeeper>().Single();
        List<Guid> stock = keeper.GetItemsForSale().Select(x => x.Id).ToList();
        await guest.SubmitActionAsync(new RestAction(keeper, 4));
        await host.SettleAsync(clients);
        await host.TickAsync(clients);

        Assert.All(clients, client =>
        {
            Assert.Equal("08:00", client.World.Clock);
            Assert.Equal(TimeMode.TurnBased, client.World.TimeMode);
            Assert.All(client.World.Players, player => Assert.Equal(488, player.Gold));
            Assert.All(client.World.Players, player => Assert.Equal(100, player.GetResourceCurrentValue(CharacterResource.Food)));
            Assert.Empty(client.World.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Innkeeper>().Single().GetItemsForSale().Select(x => x.Id).Intersect(stock));
            Assert.All(client.World.GetMaps().Where(x => x.PopulationRules.Any(rule => rule.CharacterType.EndsWith(".Bandit"))), forest => Assert.InRange(forest.Inhabitants.Values.Select(x => x.Object).OfType<Wolf>().Count(), 4, 6));
        });
        Assert.True(guest.IsMyTurn);
        await host.AssertInSyncAsync(clients);
    }
}
