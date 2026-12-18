using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Multiplayer.Client;
using ConsoleRoguelike.Multiplayer.Messages;
using Xunit.Abstractions;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

/// <summary>
/// Games played through a <see cref="Multiplayer.Server.GameServer"/> by <see cref="GameClient"/>s: every client's world stays the
/// server's, update after update, including deaths, resurrections, map changes, new items, disconnections and desyncs.
/// </summary>
public class GameServerGameTests : IAsyncDisposable
{
    private static readonly Point East = new Point(1, 0);
    private static readonly Point South = new Point(0, 1);

    private readonly ITestOutputHelper _output;
    private GameTestHost _game = new GameTestHost();

    public GameServerGameTests(ITestOutputHelper output)
    {
        _output = output;
    }

    public ValueTask DisposeAsync()
    {
        return _game.DisposeAsync();
    }

    private async Task<List<GameClient>> StartAsync(Action<World> customize, params string[] names)
    {
        await _game.DisposeAsync();
        _game = new GameTestHost(playerNames => TestGames.CreateWorld(playerNames, customize));
        return await _game.StartGameAsync(names);
    }

    private async Task ActAsync(GameClient client, CharacterAction action, params GameClient[] everyone)
    {
        Assert.True(await client.SubmitActionAsync(action));
        await _game.UntilAsync(() => !client.IsActionPending, everyone);
        await _game.SettleAsync(everyone);
    }

    [Fact]
    public async Task Start_EveryoneHasTheServersWorldAndTheirOwnHero()
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");

        await _game.AssertInSyncAsync(clients.ToArray());
        Assert.Equal("Ana", clients[0].Hero.Name);
        Assert.Equal("Bo", clients[1].Hero.Name);
        Assert.Same(clients[1].World.Players[1], clients[1].Hero);
        Assert.Equal(new[] { "Ana", "Bo" }, clients[0].Players.Select(x => x.Name));
    }

    [Fact]
    public async Task Start_InitialPerceptionLevelUpIsPresentedAfterTheSnapshot()
    {
        List<GameClient> clients = await StartAsync(world =>
        {
            for (int x = 2; x <= 6; x++)
                world.CurrentMap.AddInhabitant(new Citizen(Guid.NewGuid(), $"Citizen {x}"), new Point(x, 1));
            world.Initialize();
        }, "Ana");
        GameClient client = clients.Single();

        await _game.UntilAsync(() => _game.Events[client].OfType<CharacterBaseSkillLevelChangedEvent>().Any(), client);

        Assert.Equal(1, client.Hero.GetSkill(CharacterSkill.Perception));
        CharacterBaseSkillLevelChangedEvent levelUp = Assert.Single(_game.Events[client].OfType<CharacterBaseSkillLevelChangedEvent>());
        Assert.Equal(CharacterSkill.Perception, levelUp.Skill);
        Assert.Same(client.Hero, levelUp.Character);
        await _game.AssertInSyncAsync(client);
    }

    [Fact]
    public async Task Start_OnlyThePlayerWhoseTurnItIsCanAct()
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");

        Assert.True(clients[0].IsMyTurn);
        Assert.False(clients[1].IsMyTurn);
        Assert.False(await clients[1].SubmitActionAsync(new PassAction()));
    }

    [Fact]
    public async Task Walking_EveryoneSeesItWithTheirOwnObjects()
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");
        GameClient ana = clients[0];
        GameClient bo = clients[1];

        await ActAsync(ana, new WalkAction(South), ana, bo);

        CharacterWalkedEvent walked = _game.Events[bo].OfType<CharacterWalkedEvent>().Single(x => x.Character.Name == "Ana");
        Assert.Same(bo.World.Players[0], walked.Character);
        Assert.Equal(new Point(1, 2), walked.NewPosition);
        Assert.Equal(new Point(1, 2), bo.World.CurrentMap.GetInhabitantPosition(bo.World.Players[0]));
        await _game.AssertInSyncAsync(ana, bo);
    }

    [Fact]
    public async Task Walking_SendsALightUpdate()
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");
        int before = _game.Recording.Sent.Count;

        await ActAsync(clients[0], new WalkAction(South), clients.ToArray());

        List<(string Type, int Size)> sent = _game.Recording.Sent.Skip(before).Where(x => x.Type is not "Ping" and not "Pong").ToList();
        _output.WriteLine(string.Join(", ", sent.Select(x => $"{x.Type}: {x.Size} bytes")));
        //Who sent the action is also told that it left the queue.
        Assert.All(sent, x => Assert.Contains(x.Type, new[] { nameof(StateUpdate), nameof(ActionResolved) }));
        Assert.All(sent, x => Assert.InRange(x.Size, 1, 2000));
    }

    [Fact]
    public async Task InvalidAction_IsRejectedWithItsResultAndThePlayerKeepsItsTurn()
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");
        GameClient ana = clients[0];
        List<(ActionRejectionReason Reason, ActionResult Result)> rejections = new List<(ActionRejectionReason, ActionResult)>();
        ana.ActionRejected += (reason, result) => rejections.Add((reason, result));
        int before = _game.Recording.Sent.Count;

        //Bo is standing east of Ana.
        await ActAsync(ana, new WalkAction(East), ana, clients[1]);

        (ActionRejectionReason reason, ActionResult result) = Assert.Single(rejections);
        Assert.Equal(ActionRejectionReason.Invalid, reason);
        Assert.IsType<InvalidMovementResult>(result);
        Assert.True(ana.IsMyTurn);
        await _game.AssertInSyncAsync(clients.ToArray());
        Assert.DoesNotContain(_game.Recording.Sent.Skip(before), x => x.Type == nameof(StateUpdate));
    }

    [Fact]
    public async Task ManyTurns_EveryClientsWorldStaysTheServers()
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo", "Cid");
        Random random = new Random(3);
        Point[] directions = { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) };

        for (int step = 0; step < 60; step++)
        {
            GameClient current = GameTestHost.Current(clients);
            int roll = random.Next(10);
            CharacterAction action = roll switch
            {
                < 6 => new WalkAction(directions[random.Next(4)]),
                < 9 => new PassAction(),
                _ => new CastSelfTargetAbilityAction(new BerrycraftAbility()),
            };

            await ActAsync(current, action, clients.ToArray());
            await _game.AssertInSyncAsync(clients.ToArray());
        }

        Assert.All(clients, x => Assert.Equal(_game.Server.Version, x.Version));
    }

    [Fact]
    public async Task NewItems_ReachEveryClient()
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");
        GameClient ana = clients[0];
        int itemsBefore = clients[1].World.Players[0].GetItems().Count;

        await ActAsync(ana, new CastSelfTargetAbilityAction(new BerrycraftAbility()), clients.ToArray());

        Assert.Equal(itemsBefore + 1, clients[1].World.Players[0].GetItems().Count);
        Assert.Contains(_game.Events[clients[1]], x => x.GetType().Name == "BerrycraftAbilityEvent");
        await _game.AssertInSyncAsync(clients.ToArray());
    }

    [Fact]
    public async Task SuccessiveTrades_UpdateBothClientsWithoutEndingTheTurn()
    {
        Blacksmith merchant = new Blacksmith(Guid.NewGuid(), "Merchant");
        List<GameClient> clients = await StartAsync(world =>
        {
            merchant.AddItem(new Apple(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)));
            merchant.AddItem(new Apple(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)));
            world.CurrentMap.AddInhabitant(merchant, new Point(1, 2));
            world.Players[0].AlterGold(100, new EventBag());
        }, "Ana", "Bo");
        GameClient ana = clients[0];
        GameClient bo = clients[1];
        Blacksmith seller = (Blacksmith)ana.World.CurrentMap.GetInhabitantAt(new Point(1, 2));
        int round = ana.World.CurrentRound;

        for (int purchase = 0; purchase < 2; purchase++)
            await ActAsync(ana, new BuyItemsAction(new List<Item> { seller.GetItems().First() }, seller), ana, bo);

        Assert.Empty(seller.GetItems());
        Assert.Equal(2, bo.World.Players[0].GetItems().OfType<Apple>().Count());
        await ActAsync(ana, new SellItemsAction(new List<Item> { ana.Hero.GetItems().OfType<Apple>().First() }, seller), ana, bo);

        Assert.Single(seller.GetItems());
        Assert.Single(bo.World.Players[0].GetItems().OfType<Apple>());
        Assert.Equal(round, ana.World.CurrentRound);
        Assert.True(ana.IsMyTurn);
        await _game.AssertInSyncAsync(ana, bo);
    }

    [Fact]
    public async Task DeathAndResurrection_AreTheSameForEveryone()
    {
        //Bo is starving with 1 HP: it dies when its first turn ends.
        List<GameClient> clients = await StartAsync(world =>
        {
            world.Players[1].AlterResourceCurrentValue(CharacterResource.Food, -100, new EventBag());
            world.Players[1].AlterResourceCurrentValue(CharacterResource.Hp, -99, new EventBag());
        }, "Ana", "Bo");
        GameClient ana = clients[0];
        GameClient bo = clients[1];

        await ActAsync(ana, new PassAction(), ana, bo);
        await ActAsync(bo, new PassAction(), ana, bo);

        Assert.True(ana.World.Players[1].IsDead);
        Headstone headstone = Assert.IsType<Headstone>(ana.World.CurrentMap.GetInhabitantAt(new Point(2, 1)));
        Assert.Contains(_game.Events[ana], x => x is HeadstoneRaisedEvent);
        await _game.AssertInSyncAsync(ana, bo);

        await ActAsync(ana, new ResurrectAction(headstone), ana, bo);

        Assert.False(bo.Hero.IsDead);
        Assert.Equal(new Point(2, 1), bo.World.CurrentMap.GetInhabitantPosition(bo.Hero));
        Assert.Contains(_game.Events[bo], x => x is PlayerCharacterResurrectedEvent);
        await _game.AssertInSyncAsync(ana, bo);
    }

    [Fact]
    public async Task ChangingMap_TheWholePartyTravelsForEveryone()
    {
        TileMap other = null;
        List<GameClient> clients = await StartAsync(world =>
        {
            other = new TileMap(new Tile[10, 10]);
            world.CurrentMap.AddTransition(new Point(1, 2), new MapTransition(other, new Point(5, 5)));
        }, "Ana", "Bo");

        await ActAsync(clients[0], new WalkAction(South), clients.ToArray());

        Assert.All(clients, x => Assert.Equal(other.Id, x.World.CurrentMap.Id));
        Assert.All(clients, x => Assert.True(x.World.CurrentMap.InhabitantExists(x.Hero)));
        await _game.AssertInSyncAsync(clients.ToArray());
    }

    [Fact]
    public async Task ChangingMap_TheNextPlayerGetsTheTurnAndTheTravellerAfterThem()
    {
        List<GameClient> clients = await StartAsync(world =>
        {
            TileMap other = new TileMap(new Tile[10, 10]);
            world.CurrentMap.AddTransition(new Point(1, 2), new MapTransition(other, new Point(5, 5)));
        }, "Ana", "Bo");
        GameClient ana = clients[0];
        GameClient bo = clients[1];

        await ActAsync(ana, new WalkAction(South), ana, bo);

        //The step that changed map consumed Ana's turn, so nobody would act if the server waited for an action.
        await _game.UntilAsync(() => bo.IsMyTurn, ana, bo);
        Assert.False(ana.IsMyTurn);
        await ActAsync(bo, new PassAction(), ana, bo);
        await _game.UntilAsync(() => ana.IsMyTurn, ana, bo);
        await _game.AssertInSyncAsync(ana, bo);
    }

    [Fact]
    public async Task ChangingMapAlone_TheTurnComesBackToThePlayer()
    {
        TileMap other = null;
        List<GameClient> clients = await StartAsync(world =>
        {
            other = new TileMap(new Tile[10, 10]);
            other.AddInhabitant(new Citizen(Guid.NewGuid(), "Local"), new Point(1, 1));
            world.CurrentMap.AddTransition(new Point(1, 2), new MapTransition(other, new Point(5, 5)));
        }, "Ana");
        GameClient ana = clients[0];

        await ActAsync(ana, new WalkAction(South), ana);

        await _game.UntilAsync(() => ana.IsMyTurn, ana);
        Assert.Equal(other.Id, ana.World.CurrentMap.Id);
        await _game.AssertInSyncAsync(ana);
    }

    [Fact]
    public async Task ACorruptedWorld_IsDetectedAndRepairedWithASnapshot()
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");
        GameClient bo = clients[1];
        int replaced = 0;
        bo.WorldReplaced += () => replaced++;
        //A change no update repairs on its own: an entity that changes is restored from all its values, a tile isn't.
        bo.World.CurrentMap.SetTile(10, 10, Tile.StoneWall);

        await clients[0].SubmitActionAsync(new PassAction());
        await _game.UntilAsync(() => replaced == 1, clients.ToArray());

        await _game.AssertInSyncAsync(clients.ToArray());
        Assert.Equal(Tile.StoneFloor, bo.World.CurrentMap.Tiles[10, 10]);
    }

    [Fact]
    public async Task DisconnectedPlayer_IsSeenAwayAndPassesItsTurns()
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");
        GameClient ana = clients[0];
        GameClient bo = clients[1];

        await bo.LeaveAsync("Lunch");
        await _game.UntilAsync(() => ana.AwayPlayers.Contains(bo.PlayerId.Value), ana);
        int round = ana.World.CurrentRound;
        await ActAsync(ana, new PassAction(), ana);

        Assert.True(ana.IsMyTurn);
        Assert.True(ana.World.CurrentRound > round);
        Assert.True(ana.World.CurrentMap.InhabitantExists(ana.World.Players[1]));
        Assert.False(_game.Server.Lobby.Players.Single(x => x.Name == "Bo").Connected);
        await _game.AssertInSyncAsync(ana);
    }

    [Fact]
    public async Task ReconnectingByName_GetsTheGameBackWithTheSameHero()
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");
        GameClient ana = clients[0];
        Guid boHero = clients[1].Hero.Id;
        await clients[1].LeaveAsync("Crash");
        await _game.UntilAsync(() => ana.AwayPlayers.Any(), ana);
        await ActAsync(ana, new WalkAction(South), ana);

        GameClient back = _game.CreateClient();
        Assert.True((await _game.TryJoinAsync(back, "Bo")).Joined);
        await _game.UntilAsync(() => back.World is not null && !ana.AwayPlayers.Any(), ana, back);

        Assert.Equal(boHero, back.Hero.Id);
        await _game.AssertInSyncAsync(ana, back);
        await ActAsync(ana, new PassAction(), ana, back);
        Assert.True(back.IsMyTurn);
        await ActAsync(back, new WalkAction(East), ana, back);
        await _game.AssertInSyncAsync(ana, back);
    }

    [Fact]
    public async Task EveryPlayerDead_BackToTheLobby()
    {
        List<GameClient> clients = await StartAsync(world =>
        {
            foreach (PlayerCharacter player in world.Players)
            {
                player.AlterResourceCurrentValue(CharacterResource.Food, -100, new EventBag());
                player.AlterResourceCurrentValue(CharacterResource.Hp, -99, new EventBag());
            }
        }, "Ana", "Bo");

        await ActAsync(clients[0], new PassAction(), clients.ToArray());
        await ActAsync(clients[1], new PassAction(), clients.ToArray());
        await _game.UntilAsync(() => clients.All(x => x.Lobby.InGame == false && x.World is null), clients.ToArray());

        Assert.All(clients, x => Assert.Contains(_game.Events[x], evt => evt is AllPlayersDiedEvent));
        Assert.Equal(2, _game.Server.Lobby.Players.Count);
    }

    private static void AddCitizens(World world, int count)
    {
        for (int i = 0; i < count; i++)
        {
            world.CurrentMap.AddInhabitant(new Citizen(Guid.NewGuid(), $"Citizen {i}"), new Point(i % 14, 4 + i / 14));
        }
    }

    [Fact]
    public async Task CrowdedMap_AlwaysGivesTheTurnBackToThePlayer()
    {
        List<GameClient> clients = await StartAsync(world =>
        {
            AddCitizens(world, 60);
            world.Initialize();
        }, "Ana");
        GameClient ana = clients[0];

        for (int i = 0; i < 3; i++)
        {
            await _game.UntilAsync(() => ana.IsMyTurn, ana);
            await ActAsync(ana, new PassAction(), ana);
        }

        await _game.UntilAsync(() => ana.IsMyTurn, ana);
        await _game.AssertInSyncAsync(ana);
    }

    [Fact]
    public async Task TheWholeCity_WithItsTradersStocksAndStories_IsTheSameForEveryone()
    {
        await _game.DisposeAsync();
        _game = new GameTestHost(playerNames => new WorldGenerator().Generate(playerNames));
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");
        GameClient ana = clients[0];
        await _game.UntilAsync(() => ana.IsMyTurn, clients.ToArray());
        await _game.AssertInSyncAsync(clients.ToArray());
        List<BaseTrader> traders = ana.World.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<BaseTrader>().ToList();
        Assert.Equal(8, traders.Count);

        foreach (BaseTrader trader in traders)
        {
            ConversationChoice story = trader.Conversation.HomePage.Choices.OfType<ChangePageConversationChoice>().Single();
            await ActAsync(ana, new ExecuteConversationChoiceAction(new Dialog(trader), story), clients.ToArray());
            foreach (GameClient client in clients)
            {
                Assert.Contains(_game.Events[client].OfType<ConversationChoiceExecutedEvent>(),
                                x => x.Choice.GetType() == story.GetType() && x.Character == client.World.Players[0]);
            }

            //The banker sells nothing.
            Item item = trader.GetItemsForSale().OrderBy(x => x.Value).FirstOrDefault();
            if (item is not null && BuyItemsAction.CalculateBuyPrice(item, ana.Hero, trader) <= ana.Hero.Gold)
            {
                await ActAsync(ana, new BuyItemsAction(new List<Item> { item }, trader), clients.ToArray());
                Assert.True(ana.Hero.HasItem(item));
            }
        }

        await _game.AssertInSyncAsync(clients.ToArray());
    }

    [Fact]
    public async Task TheWholeCity_ItsPostsAndItsStash_AreTheSameForEveryone()
    {
        await _game.DisposeAsync();
        _game = new GameTestHost(playerNames => new WorldGenerator().Generate(playerNames));
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");
        (GameClient ana, GameClient bo) = (clients[0], clients[1]);
        await _game.UntilAsync(() => ana.IsMyTurn, clients.ToArray());
        BankVault Vault(GameClient client) => client.World.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<BankVault>().Single();
        Item item = ana.Hero.GetItems().First();
        int boGold = bo.Hero.Gold;

        await ActAsync(ana, new DepositItemsAction(new List<Item> { item }, Vault(ana)), clients.ToArray());
        await ActAsync(ana, new DepositGoldAction(120, Vault(ana)), clients.ToArray());

        Assert.Equal((1, 120), (Vault(bo).GetItems().Count, Vault(bo).Gold));
        Assert.False(ana.Hero.HasItem(item));
        Assert.Equal(new Point(63, 38), bo.World.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<TownCrier>().Single().Post);
        await _game.AssertInSyncAsync(clients.ToArray());

        await ActAsync(ana, new PassAction(), clients.ToArray());
        await _game.UntilAsync(() => bo.IsMyTurn, clients.ToArray());
        await ActAsync(bo, new WithdrawItemsAction(Vault(bo).GetItems(), Vault(bo)), clients.ToArray());
        await ActAsync(bo, new WithdrawGoldAction(120, Vault(bo)), clients.ToArray());

        Assert.Contains(bo.Hero.GetItems(), x => x.Id == item.Id);
        Assert.Equal(boGold + 120, bo.Hero.Gold);
        Assert.Empty(Vault(ana).GetItems());
        Assert.Contains(_game.Events[ana].OfType<CharacterWithdrewGoldEvent>(), x => x.Amount == 120);
        await _game.AssertInSyncAsync(clients.ToArray());
    }

    [Fact]
    public async Task LastLivingPlayerLeaving_WhileTheDeadAreConnected_TheGameWaitsUntilTheyComeBack()
    {
        List<GameClient> clients = await StartAsync(world =>
        {
            world.Players[0].Die(world, new EventBag());
            world.AdvanceTurn();
        }, "Ana", "Bo");
        GameClient ana = clients[0];
        int round = ana.World.CurrentRound;

        await clients[1].LeaveAsync("Lunch");
        await _game.UntilAsync(() => ana.AwayPlayers.Any(), ana);
        await _game.SettleAsync(ana);

        Assert.Equal(round, ana.World.CurrentRound);
        Assert.Equal(100, ana.World.Players[1].GetResourceCurrentValue(CharacterResource.Food));
        Assert.True(ana.Lobby.InGame);

        GameClient back = _game.CreateClient();
        Assert.True((await _game.TryJoinAsync(back, "Bo")).Joined);
        await _game.UntilAsync(() => back.World is not null && back.IsMyTurn, ana, back);
        await ActAsync(back, new PassAction(), ana, back);
        Assert.True(back.World.CurrentRound > round);
    }

    [Fact]
    public async Task LastLivingConnectedPlayerKilled_WhileTheAwayPassTheirTurns_TheGameWaits()
    {
        List<GameClient> clients = await StartAsync(world =>
        {
            world.Players[0].AlterResourceCurrentValue(CharacterResource.Hp, -99, new EventBag());
            Character wolf = world.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Wolf>().First();
            world.CurrentMap.MoveInhabitant(wolf, new Point(1, 2));
        }, "Ana", "Bo");
        GameClient ana = clients[0];
        await clients[1].LeaveAsync("Lunch");
        await _game.UntilAsync(() => ana.AwayPlayers.Any(), ana);
        int round = ana.World.CurrentRound;

        //A wolf's attack can miss. Exercise the round on which the connected player actually dies.
        for (int i = 0; i < 20 && !ana.Hero.IsDead; i++)
        {
            round = ana.World.CurrentRound;
            await ActAsync(ana, new PassAction(), ana);
        }

        Assert.True(ana.Hero.IsDead);
        Assert.False(ana.World.Players[1].IsDead);
        Assert.Equal(round + 1, ana.World.CurrentRound);
        Assert.True(ana.Lobby.InGame);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task IntendedTarget_ReachesTheServer_WhichOnlyAttacksWhoWasMeant(bool meantBo)
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo", "Cy");
        GameClient ana = clients[0];
        List<ActionResult> rejections = new List<ActionResult>();
        ana.ActionRejected += (reason, result) => rejections.Add(result);
        Point east = ana.World.CurrentMap.GetInhabitantPosition(ana.Hero) + East;
        PlayerCharacter meant = ana.World.Players[meantBo ? 1 : 2];

        await ActAsync(ana, new MeleeAttackAction(east, meant), clients.ToArray());

        Assert.Equal(meantBo, !rejections.OfType<InvalidTargetResult>().Any());
        Assert.Equal(meantBo, !ana.IsMyTurn);
        await _game.AssertInSyncAsync(clients.ToArray());
    }
}
