using ConsoleRoguelike.Demo.Inhabitants.Resources;
using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.Demo.Characters.Actions.Results;
using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.Multiplayer.Client;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

public class ThreePlayerWorldTimeTests
{
    [Fact]
    public async Task ThreePlayersOverTcp_ReceiveClosingWarningsOnlyForOccupants()
    {
        await using GameTestHost host = new(names =>
        {
            World world = new WorldGenerator().Generate(names);
            TileMap map = world.CurrentMap;
            Premises shop = map.Premises.Single(x => x.Place == "Jewellery");
            foreach (PlayerCharacter player in world.Players.Take(2))
                map.MoveInhabitant(player, shop.Interior.First(x => !map.IsOccupied(x)));
            world.AdvanceRounds(11 * WorldClock.RoundsPerHour - 1, new EventBag());
            return world;
        }, timeMode: TimeMode.Continuous, useTcpGuests: true);
        GameClient[] clients = (await host.StartGameAsync("Host", "Guest One", "Guest Two")).ToArray();
        await host.TickAsync(clients);
        await host.UntilAsync(() => clients.All(x => x.World.Clock == "19:00"), clients);
        Assert.All(clients, client =>
        {
            Assert.Equal(client.World.Players.Take(2).Select(x => x.Id).OrderBy(x => x), host.Events[client].OfType<ShopClosingSoonEvent>().Select(x => x.Player.Id).OrderBy(x => x));
            Assert.All(client.World.CurrentMap.Premises.SelectMany(x => x.Doors), door => Assert.True(client.World.CurrentMap.IsWalkable(door)));
        });
        await host.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task ThreePlayersOverTcp_InsufficientFundsRejectRest_AndAffordableRestCrossesMidnight()
    {
        await using GameTestHost host = new(names =>
        {
            World world = new WorldGenerator().Generate(names);
            TileMap map = world.CurrentMap;
            Premises inn = map.Premises.Single(x => x.AlwaysOpen);
            foreach (PlayerCharacter player in world.Players)
            {
                map.MoveInhabitant(player, inn.Interior.First(x => !map.IsOccupied(x)));
                player.AlterResourceCurrentValue(CharacterResource.Hp, -80, new EventBag());
            }
            PlayerCharacter poor = world.Players[2];
            poor.AlterGold(15 - poor.Gold, new EventBag());
            world.AdvanceRounds(16 * WorldClock.RoundsPerHour - 5, new EventBag());
            return world;
        }, timeMode: TimeMode.Continuous, useTcpGuests: true);
        GameClient[] clients = (await host.StartGameAsync("Host", "Guest One", "Guest Two")).ToArray();
        GameClient guest = clients[1];
        int round = guest.World.CurrentRound;
        List<ActionResult> failures = new();
        guest.ActionRejected += (_, result) => failures.Add(result);
        Assert.True(await guest.SubmitActionAsync(new RestAction(Keeper(guest), 8)));
        await host.SettleAsync(clients);
        await host.TickAsync(clients);
        await host.UntilAsync(() => failures.OfType<PartyMemberCannotPayRestResult>().Any(), clients);
        Assert.All(clients, client =>
        {
            Assert.Equal(round + 1, client.World.CurrentRound);
            Assert.Equal(new[] { 500, 500, 15 }, client.World.Players.Select(x => x.Gold));
        });
        await host.AssertInSyncAsync(clients);
        round = guest.World.CurrentRound;
        int[] food = guest.World.Players.Select(x => x.GetResourceCurrentValue(CharacterResource.Food)).ToArray();
        int[] hp = guest.World.Players.Select(x => x.GetResourceCurrentValue(CharacterResource.Hp)).ToArray();
        Assert.True(await guest.SubmitActionAsync(new RestAction(Keeper(guest), 4)));
        await Task.Delay(70);
        host.Update(clients);
        await host.SettleAsync(clients);
        await host.TickAsync(clients);
        await host.UntilAsync(() => clients.All(x => x.World.TimeMode == TimeMode.TurnBased), clients);
        Assert.All(clients, client =>
        {
            Assert.Equal(round + 4 * WorldClock.RoundsPerHour, client.World.CurrentRound);
            Assert.Equal(2, WorldClock.Day(client.World.CurrentRound));
            Assert.Equal(new[] { 488, 488, 3 }, client.World.Players.Select(x => x.Gold));
            Assert.Equal(food, client.World.Players.Select(x => x.GetResourceCurrentValue(CharacterResource.Food)));
            Assert.Equal(hp.Select((value, i) => Math.Min(client.World.Players[i].GetResourceMaxValue(CharacterResource.Hp), value + (int)Math.Ceiling(client.World.Players[i].GetResourceMaxValue(CharacterResource.Hp) / 2.0))), client.World.Players.Select(x => x.GetResourceCurrentValue(CharacterResource.Hp)));
        });
        await host.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task ThreePlayersOverTcp_DawnSkipsOccupiedForestAndReplenishesRemoteForest()
    {
        await using GameTestHost host = new(names =>
        {
            World world = new WorldGenerator().Generate(names);
            TileMap active = world.GetMaps().Single(x => x.NameId == "north-forest");
            TileMap remote = world.GetMaps().Single(x => x.NameId == "south-forest");
            Point arrival = active.Inhabitants.Values.First(x => x.Object is Wolf).Position;
            foreach (TileMap map in new[] { active, remote })
            {
                Tree tree = map.Inhabitants.Values.Select(x => x.Object).OfType<Tree>().First();
                map.DepletedResources.Add(new DepletedResource(typeof(Tree).FullName, map.GetInhabitantPosition(tree)));
                map.RemoveInhabitant(tree);
            }
            foreach (TileMap map in new[] { active, remote })
                foreach (Wolf wolf in map.Inhabitants.Values.Select(x => x.Object).OfType<Wolf>().ToList())
                    map.RemoveInhabitant(wolf);
            world.ChangeMap(active, arrival, world.Players[0]);
            world.AdvanceRounds(22 * WorldClock.RoundsPerHour - 1, new EventBag());
            return world;
        }, timeMode: TimeMode.Continuous, useTcpGuests: true);
        GameClient[] clients = (await host.StartGameAsync("Host", "Guest One", "Guest Two")).ToArray();
        TileMap city = clients[0].World.GetMaps().Single(x => x.NameId == "lindernix");
        List<Guid> stock = city.Inhabitants.Values.Select(x => x.Object).OfType<Blacksmith>().Single().GetItemsForSale().Select(x => x.Id).ToList();
        Dictionary<Guid, Point> depletedSites = clients[0].World.GetMaps().Where(x => x.DepletedResources.Count > 0)
            .ToDictionary(x => x.Id, x => x.DepletedResources.Single().Position);
        Assert.Equal(2, depletedSites.Count);
        await host.TickAsync(clients);
        await host.UntilAsync(() => clients.All(x => x.World.Clock == "06:00"), clients);
        Assert.All(clients, client =>
        {
            Assert.DoesNotContain(client.World.CurrentMap.Inhabitants.Values, x => x.Object is Wolf);
            TileMap remote = client.World.GetMaps().Single(x => x.NameId == "south-forest");
            Assert.InRange(remote.Inhabitants.Values.Count(x => x.Object is Wolf), 4, 6);
            foreach (TileMap map in new[] { client.World.CurrentMap, remote })
            {
                Assert.Empty(map.DepletedResources);
                Assert.DoesNotContain(map.Inhabitants.Values, x => x.Object is Tree && x.Position == depletedSites[map.Id]);
            }
            TileMap remoteCity = client.World.GetMaps().Single(x => x.NameId == "lindernix");
            Assert.Empty(remoteCity.Inhabitants.Values.Select(x => x.Object).OfType<Blacksmith>().Single().GetItemsForSale().Select(x => x.Id).Intersect(stock));
        });
        await host.AssertInSyncAsync(clients);
        AssertLightingMatches(clients);
    }

    [Fact]
    public async Task ThreePlayersOverTcp_CloseShops_RestThroughDawn_AndContinuePlaying()
    {
        await using GameTestHost host = new(names =>
        {
            World world = new WorldGenerator().Generate(names);
            TileMap city = world.CurrentMap;
            Premises inn = city.Premises.Single(x => x.AlwaysOpen);
            Premises shop = city.Premises.Single(x => x.Place == "Jewellery");
            foreach (PlayerCharacter player in world.Players.Take(2))
                city.MoveInhabitant(player, inn.Interior.Last(x => !city.IsOccupied(x)));
            city.MoveInhabitant(world.Players[2], shop.Doors.First(x => !city.IsOccupied(x)));
            foreach (PlayerCharacter player in world.Players)
                player.AlterResourceCurrentValue(CharacterResource.Hp, -30, new EventBag());
            TileMap forest = world.GetMaps().Single(x => x.NameId == "north-forest");
            foreach (Character creature in forest.Inhabitants.Values.Select(x => x.Object).OfType<Character>().Where(x => x is Wolf or Bandit).ToList())
                forest.RemoveInhabitant(creature);
            world.AdvanceRounds(12 * WorldClock.RoundsPerHour - 5, new EventBag());
            return world;
        }, timeMode: TimeMode.Continuous, useTcpGuests: true);

        GameClient[] clients = (await host.StartGameAsync("Host", "Guest One", "Guest Two")).ToArray();
        GameClient firstGuest = clients[1];
        GameClient secondGuest = clients[2];
        int replacements = 0;
        foreach (GameClient client in clients)
            client.WorldReplaced += () => replacements++;
        await host.AssertInSyncAsync(clients);
        Assert.All(clients, client => Assert.Equal("19:59", client.World.Clock));
        List<Guid> oldStock = Merchant(clients[0]).GetItemsForSale().Select(x => x.Id).ToList();

        async Task Tick()
        {
            int version = host.Server.Version;
            await host.TickAsync(clients);
            await host.UntilAsync(() => clients.All(x => x.Version > version), clients);
        }

        async Task SubmitAndTick(GameClient client, CharacterAction action)
        {
            Assert.True(await client.SubmitActionAsync(action));
            await Task.Delay(70);
            host.Update(clients);
            await host.SettleAsync(clients);
            await Tick();
        }

        for (int i = 0; i < 4; i++)
        {
            await Tick();
            Assert.All(clients, client => Assert.Equal("19:59", client.World.Clock));
        }
        await Tick();
        Assert.All(clients, client =>
        {
            Assert.Equal("20:00", client.World.Clock);
            Assert.All(client.World.CurrentMap.Premises.Where(x => !x.AlwaysOpen).SelectMany(x => x.Doors), door => Assert.False(client.World.CurrentMap.IsWalkable(door)));
            Assert.All(Inn(client).Doors, door => Assert.True(client.World.CurrentMap.IsWalkable(door)));
            Assert.False(client.World.CurrentMap.Premises.Single(x => x.Place == "Jewellery").Contains(client.World.CurrentMap.GetInhabitantPosition(client.World.Players[2])));
            Assert.Contains(host.Events[client].OfType<ShopClosedEvent>(), x => x.Player.Id == secondGuest.Hero.Id);
        });
        await host.AssertInSyncAsync(clients);
        AssertLightingMatches(clients);

        List<ActionResult> failures = new();
        secondGuest.ActionRejected += (_, result) => failures.Add(result);
        await SubmitAndTick(secondGuest, new BuyItemsAction(new() { Merchant(secondGuest).GetItemsForSale().First() }, Merchant(secondGuest)));
        await host.UntilAsync(() => failures.OfType<ShopClosedResult>().Any(), clients);
        List<ActionResult> restFailures = new();
        firstGuest.ActionRejected += (_, result) => restFailures.Add(result);
        int beforeFailure = firstGuest.World.CurrentRound;
        int[] gold = firstGuest.World.Players.Select(x => x.Gold).ToArray();
        await SubmitAndTick(firstGuest, new RestAction(Keeper(firstGuest), 10));
        await host.UntilAsync(() => restFailures.OfType<PartyMemberOutsideInnResult>().Any(), clients);
        Assert.Equal(beforeFailure + 1, firstGuest.World.CurrentRound);
        Assert.Equal(gold, firstGuest.World.Players.Select(x => x.Gold));

        //The remote player actually walks to the inn through networked move requests.
        for (int i = 0; i < 60 && !Inn(secondGuest).Interior.Contains(secondGuest.World.CurrentMap.GetInhabitantPosition(secondGuest.Hero)); i++)
        {
            TileMap map = secondGuest.World.CurrentMap;
            Point position = map.GetInhabitantPosition(secondGuest.Hero);
            List<Point> path = Inn(secondGuest).Interior.Where(x => !map.IsOccupied(x))
                .OrderBy(x => Math.Abs(x.X - position.X) + Math.Abs(x.Y - position.Y))
                .Select(x => map.FindPath(position, x, avoidTransitions: true)).First(x => x.Count > 0);
            await SubmitAndTick(secondGuest, new WalkAction(path[0] - position));
        }
        Assert.All(secondGuest.World.Players, player => Assert.Contains(secondGuest.World.CurrentMap.GetInhabitantPosition(player), Inn(secondGuest).Interior));
        int round = firstGuest.World.CurrentRound;
        int[] food = firstGuest.World.Players.Select(x => x.GetResourceCurrentValue(CharacterResource.Food)).ToArray();
        await SubmitAndTick(firstGuest, new RestAction(Keeper(firstGuest), 10));
        Assert.All(clients, client =>
        {
            Assert.Equal(round + 10 * WorldClock.RoundsPerHour, client.World.CurrentRound);
            Assert.Equal(TimeMode.TurnBased, client.World.TimeMode);
            Assert.Equal(gold.Select(x => x - 30), client.World.Players.Select(x => x.Gold));
            Assert.Equal(food, client.World.Players.Select(x => x.GetResourceCurrentValue(CharacterResource.Food)));
            Assert.All(client.World.Players, player => Assert.Equal(player.GetResourceMaxValue(CharacterResource.Hp), player.GetResourceCurrentValue(CharacterResource.Hp)));
            Assert.Equal(3, host.Events[client].OfType<CharacterRestedEvent>().Count());
            Assert.Empty(Merchant(client).GetItemsForSale().Select(x => x.Id).Intersect(oldStock));
            TileMap forest = client.World.GetMaps().Single(x => x.NameId == "north-forest");
            Assert.InRange(forest.Inhabitants.Values.Count(x => x.Object is Wolf), 4, 6);
            Assert.InRange(forest.Inhabitants.Values.Count(x => x.Object is Bandit), 1, 2);
            Assert.All(client.World.CurrentMap.Premises.SelectMany(x => x.Doors), door => Assert.True(client.World.CurrentMap.IsWalkable(door)));
        });
        Assert.True(firstGuest.IsMyTurn);
        await host.AssertInSyncAsync(clients);
        AssertLightingMatches(clients);

        round = firstGuest.World.CurrentRound;
        for (int i = 0; i < 3; i++)
        {
            GameClient current = GameTestHost.Current(clients);
            Assert.True(await current.SubmitActionAsync(new PassAction()));
            await host.UntilAsync(() => !current.IsActionPending, clients);
            await host.SettleAsync(clients);
        }
        Assert.All(clients, client => Assert.Equal(round + 1, client.World.CurrentRound));
        Assert.True(await secondGuest.SetTimeModeAsync(TimeMode.Continuous));
        await host.UntilAsync(() => clients.All(x => x.World.TimeMode == TimeMode.Continuous), clients);
        for (int i = 0; i < 5; i++)
            await Tick();
        Assert.All(clients, client => Assert.Equal(round + 6, client.World.CurrentRound));
        await host.AssertInSyncAsync(clients);
        Assert.Equal(0, replacements);
        Assert.All(clients, client => Assert.True(client.IsConnected));
    }

    private static Premises Inn(GameClient client) => client.World.CurrentMap.Premises.Single(x => x.AlwaysOpen);
    private static Innkeeper Keeper(GameClient client) => client.World.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Innkeeper>().Single();
    private static Jeweller Merchant(GameClient client) => client.World.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Jeweller>().Single();

    private static void AssertLightingMatches(GameClient[] clients)
    {
        foreach (GameClient client in clients)
            client.World.Lighting.Refresh(client.World.CurrentMap, client.World.IsDaylight);
        TileMap map = clients[0].World.CurrentMap;
        foreach (Point point in new Rectangle(0, 0, map.Width, map.Height).Positions())
            Assert.All(clients, client => Assert.Equal(clients[0].World.Lighting.At(point), client.World.Lighting.At(point)));
    }
}
