using System.Collections;
using System.Reflection;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.Multiplayer.Client;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Server;
using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

/// <summary>
/// Continuous time through the server, with a clock the test ticks: ticks, switches, what arrives late, waiting, pausing, saving,
/// clients that don't keep up, and ticks that fail.
/// </summary>
public class GameServerContinuousTimeTests : IAsyncDisposable
{
    private static readonly Point South = new Point(0, 1);
    private static readonly Point West = new Point(-1, 0);

    private GameTestHost _game;

    public async ValueTask DisposeAsync()
    {
        if (_game is not null)
            await _game.DisposeAsync();
    }

    private async Task<GameClient[]> StartAsync(string[] names, Action<World> customize = null, bool dedicated = false,
                                                ConnectionSettings connection = null, Logger logger = null, TimeSpan? verificationInterval = null)
    {
        _game = new GameTestHost(x => TestGames.CreateWorld(x, customize), logger: logger, dedicated: dedicated, timeMode: TimeMode.Continuous, serverConnection: connection,
                                 verificationInterval: verificationInterval);
        GameClient[] clients = (await _game.StartGameAsync(names)).ToArray();
        await _game.UntilAsync(() => _game.Clock.IsRunning, clients);
        return clients;
    }

    private Task<GameClient[]> StartPairAsync(Action<World> customize = null, bool dedicated = false)
    {
        return StartAsync(new[] { "Ana", "Bo" }, customize, dedicated);
    }

    private static Point PositionOf(GameClient client, int player)
    {
        return client.World.CurrentMap.GetInhabitantPosition(client.World.Players[player]);
    }

    private static List<ActionRejectionReason> RecordRejections(GameClient client)
    {
        List<ActionRejectionReason> reasons = new List<ActionRejectionReason>();
        client.ActionRejected += (reason, result) => reasons.Add(reason);
        return reasons;
    }

    private static void Starve(World world, int player)
    {
        world.Players[player].AlterResourceCurrentValue(CharacterResource.Food, -100, new EventBag());
        world.Players[player].AlterResourceCurrentValue(CharacterResource.Hp, -99, new EventBag());
    }

    private static void AddExitSouthOfBo(World world)
    {
        world.CurrentMap.AddTransition(new Point(2, 2), new MapTransition(new TileMap(new Tile[10, 10]), new Point(5, 5)));
    }

    //What arrived waits for Update, which is what these tests hold back.
    private static int CountWaiting<T>(GameClient client)
    {
        FieldInfo incoming = typeof(GameClient).GetField("_incoming", BindingFlags.Instance | BindingFlags.NonPublic);
        return ((IEnumerable)incoming.GetValue(client)).OfType<T>().Count();
    }

    [Fact]
    public async Task Start_EveryoneCanActAtOnce_AndNothingMovesBeforeATick()
    {
        GameClient[] clients = await StartPairAsync();

        Assert.All(clients, x => Assert.Equal(TimeMode.Continuous, x.World.TimeMode));
        Assert.All(clients, x => Assert.True(x.IsMyTurn));
        Assert.Equal(TimeMode.Continuous, _game.Server.TimeMode);
        Assert.Equal(0, clients[0].World.CurrentRound);
        Assert.Equal(0, _game.Server.Version);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task Tick_PerformsWhatEveryoneSent_InOneUpdate_AndResolvesIt()
    {
        GameClient[] clients = await StartPairAsync();
        await clients[0].SubmitActionAsync(new WalkAction(South));
        await clients[1].SubmitActionAsync(new WalkAction(South));
        await _game.SettleAsync(clients);

        Assert.Equal(0, _game.Server.Version);
        Assert.All(clients, x => Assert.True(x.IsActionQueued && x.IsMyTurn));

        await _game.TickAsync(clients);
        await _game.UntilAsync(() => clients.All(x => !x.IsActionQueued), clients);

        Assert.Equal(1, _game.Server.Version);
        Assert.Equal(new Point(1, 2), PositionOf(clients[1], 0));
        Assert.Equal(new Point(2, 2), PositionOf(clients[0], 1));
        Assert.Equal(1, clients[0].World.CurrentRound);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task Tick_WithoutActions_StillPlaysTheRound()
    {
        GameClient[] clients = await StartPairAsync();

        await _game.TickAsync(clients);
        await _game.TickAsync(clients);

        Assert.Equal(2, clients[1].World.CurrentRound);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task SeveralActionsBeforeATick_OnlyTheLastIsPerformed()
    {
        GameClient[] clients = await StartPairAsync();
        await clients[0].SubmitActionAsync(new WalkAction(South));
        await clients[0].SubmitActionAsync(new WalkAction(West));
        //The second one waits to be sent, as they came faster than they are sent.
        await _game.UntilAsync(() => SentEverything(clients[0]), clients);

        await _game.TickAsync(clients);

        Assert.Equal(new Point(0, 1), PositionOf(clients[0], 0));
    }

    private static bool SentEverything(GameClient client)
    {
        return typeof(GameClient).GetField("_heldAction", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(client) is null;
    }

    [Fact]
    public async Task AHeldKey_StaysUnderTheServersMessageLimit_AndEndsWithTheLastAction()
    {
        ConnectionSettings limited = GameTestHost.Connection with { MaxReceivedMessagesPerSecond = 50 };
        GameClient[] clients = await StartAsync(new[] { "Ana" }, connection: limited);

        for (int i = 0; i < 300; i++)
        {
            Assert.True(await clients[0].SubmitActionAsync(new WalkAction(South)));
        }
        Assert.True(await clients[0].SubmitActionAsync(new WalkAction(West)));
        await _game.UntilAsync(() => SentEverything(clients[0]), clients);
        await _game.TickAsync(clients);

        Assert.True(clients[0].IsConnected);
        Assert.Equal(new Point(0, 1), PositionOf(clients[0], 0));
    }

    [Fact]
    public async Task InvalidAction_IsToldToItsPlayerOnTheTick_AndTheTurnEnds()
    {
        GameClient[] clients = await StartPairAsync();
        List<ActionResult> results = new List<ActionResult>();
        clients[0].ActionRejected += (reason, result) => results.Add(result);
        await clients[0].SubmitActionAsync(new WalkAction(new Point(1, 0)));
        await _game.SettleAsync(clients);

        Assert.Empty(results);

        await _game.TickAsync(clients);
        await _game.UntilAsync(() => !clients[0].IsActionQueued, clients);

        Assert.IsType<InvalidMovementResult>(Assert.Single(results));
        Assert.Equal(1, clients[0].World.CurrentRound);
    }

    [Fact]
    public async Task APartialTick_LeavesQueuedWhatWasNotItsTurn()
    {
        _game = new GameTestHost();
        GameClient[] clients = (await _game.StartGameAsync("Ana", "Bo")).ToArray();
        await clients[0].SubmitActionAsync(new PassAction());
        await _game.UntilAsync(() => clients[1].IsMyTurn, clients);
        await clients[0].SetTimeModeAsync(TimeMode.Continuous);
        await _game.UntilAsync(() => clients[0].IsMyTurn, clients);
        await clients[0].SubmitActionAsync(new WalkAction(South));
        await _game.UntilAsync(() => SentEverything(clients[0]), clients);

        await _game.TickAsync(clients);

        Assert.True(clients[0].IsActionQueued);
        Assert.Equal(new Point(1, 1), PositionOf(clients[0], 0));

        await _game.TickAsync(clients);
        await _game.UntilAsync(() => !clients[0].IsActionQueued, clients);

        Assert.Equal(new Point(1, 2), PositionOf(clients[0], 0));
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task SwitchingToTurnBased_DiscardsTheQueue_StopsTheClock_AndATickOnItsWayDoesNothing()
    {
        GameClient[] clients = await StartPairAsync();
        await clients[1].SubmitActionAsync(new WalkAction(South));
        await _game.SettleAsync(clients);

        await clients[0].SetTimeModeAsync(TimeMode.TurnBased);
        await _game.UntilAsync(() => clients.All(x => x.World.TimeMode is TimeMode.TurnBased) && !clients[1].IsActionQueued, clients);
        _game.Clock.Tick();
        await _game.SettleAsync(clients);

        Assert.False(_game.Clock.IsRunning);
        Assert.Equal(new Point(2, 1), PositionOf(clients[0], 1));
        Assert.Equal(0, clients[0].World.CurrentRound);
        Assert.True(clients[0].IsMyTurn);
        Assert.False(clients[1].IsMyTurn);
        Assert.Equal(clients[0].World.Players[0].Id, Assert.Single(_game.Events[clients[1]].OfType<TimeModeChangedEvent>()).ChangedBy.Id);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task SwitchingToTheModeThereIs_SendsNothing()
    {
        GameClient[] clients = await StartPairAsync();

        await clients[0].SetTimeModeAsync(TimeMode.Continuous);
        await clients[1].SetTimeModeAsync(TimeMode.Continuous);
        await _game.SettleAsync(clients);

        Assert.Equal(0, _game.Server.Version);
        Assert.Equal(1, _game.Clock.Starts);
    }

    [Fact]
    public async Task ADeadPlayer_CanSwitch()
    {
        GameClient[] clients = await StartPairAsync(world => Starve(world, 1));
        await _game.TickAsync(clients);
        Assert.True(clients[1].Hero.IsDead);

        await clients[1].SetTimeModeAsync(TimeMode.TurnBased);

        await _game.UntilAsync(() => clients.All(x => x.World.TimeMode is TimeMode.TurnBased), clients);
    }

    [Fact]
    public async Task SwitchingBackToContinuous_StartsTheClockAgain_AndEveryoneCanAct()
    {
        GameClient[] clients = await StartPairAsync();
        await clients[0].SetTimeModeAsync(TimeMode.TurnBased);
        await _game.UntilAsync(() => !_game.Clock.IsRunning, clients);

        await clients[0].SetTimeModeAsync(TimeMode.Continuous);
        await _game.UntilAsync(() => _game.Clock.Starts == 2 && clients.All(x => x.IsMyTurn), clients);

        await _game.TickAsync(clients);
        Assert.Equal(1, clients[0].World.CurrentRound);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task AnActionChosenBeforeAPause_IsOutOfDate_AndNeverPerformed()
    {
        GameClient[] clients = await StartPairAsync();
        List<ActionRejectionReason> reasons = RecordRejections(clients[1]);
        await clients[0].SetTimeModeAsync(TimeMode.TurnBased);
        await _game.UntilAsync(() => clients[0].World.TimeMode is TimeMode.TurnBased, clients[0]);

        //Bo hasn't seen it yet.
        Assert.True(await clients[1].SubmitActionAsync(new WalkAction(South)));
        await _game.UntilAsync(() => reasons.Count == 1, clients);

        Assert.Equal(ActionRejectionReason.OutOfDate, reasons[0]);
        Assert.False(clients[1].IsActionPending || clients[1].IsActionQueued);
        Assert.Equal(new Point(2, 1), PositionOf(clients[0], 1));
    }

    [Fact]
    public async Task AnActionChosenBeforeArriving_IsOutOfDate_AndNeverPerformed()
    {
        GameClient[] clients = await StartPairAsync(world => world.CurrentMap.AddTransition(new Point(1, 2), new MapTransition(new TileMap(new Tile[10, 10]), new Point(5, 5))));
        List<ActionRejectionReason> reasons = RecordRejections(clients[1]);
        await clients[0].SubmitActionAsync(new WalkAction(South));
        await _game.SettleAsync(clients);
        await _game.TickAsync(clients[0]);

        Assert.True(await clients[1].SubmitActionAsync(new WalkAction(South)));
        await _game.UntilAsync(() => reasons.Count == 1, clients);

        Assert.Equal(ActionRejectionReason.OutOfDate, reasons[0]);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task AnActionOfWhoDiedMeanwhile_IsOutOfDate()
    {
        GameClient[] clients = await StartPairAsync(world => Starve(world, 1));
        List<ActionRejectionReason> reasons = RecordRejections(clients[1]);
        await _game.TickAsync(clients[0]);

        Assert.True(await clients[1].SubmitActionAsync(new WalkAction(South)));
        await _game.UntilAsync(() => reasons.Count == 1, clients);

        Assert.Equal(ActionRejectionReason.OutOfDate, reasons[0]);
    }

    [Fact]
    public async Task Travelling_TakesEveryone_DiscardsTheirActions_AndEveryoneExploredTheSame()
    {
        GameClient[] clients = await StartAsync(new[] { "Ana", "Bo", "Cy" }, AddExitSouthOfBo);
        //Ana sees new tiles on the map that Bo leaves in the same tick.
        await clients[0].SubmitActionAsync(new WalkAction(South));
        await clients[1].SubmitActionAsync(new WalkAction(South));
        await clients[2].SubmitActionAsync(new WalkAction(South));
        await _game.SettleAsync(clients);

        await _game.TickAsync(clients);
        await _game.UntilAsync(() => clients.All(x => !x.IsActionQueued), clients);

        Assert.All(clients, x => Assert.Equal(10, x.World.CurrentMap.Width));
        Assert.All(clients, x => Assert.True(x.World.CurrentMap.InhabitantExists(x.Hero)));
        Assert.DoesNotContain(_game.Events[clients[0]].OfType<CharacterWalkedEvent>(), x => x.Character.Id == clients[2].Hero.Id);
        Assert.Equal(2, _game.Server.Version);
        Assert.Equal(1, clients[0].World.CurrentRound);
        await _game.AssertInSyncAsync(clients);

        await _game.TickAsync(clients);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task WalkingAndDyingInTheSameTick_EveryoneExploredTheSame()
    {
        GameClient[] clients = await StartPairAsync(world => Starve(world, 1));
        await clients[1].SubmitActionAsync(new WalkAction(South));
        await _game.SettleAsync(clients);

        await _game.TickAsync(clients);

        Assert.True(clients[1].Hero.IsDead);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task EveryoneDead_TheClockStops_AndBackToTheLobby()
    {
        GameClient[] clients = await StartPairAsync(world =>
        {
            Starve(world, 0);
            Starve(world, 1);
        });

        _game.Clock.Tick();
        await _game.UntilAsync(() => clients.All(x => x.Lobby.InGame == false && x.World is null), clients);

        Assert.False(_game.Clock.IsRunning);
        Assert.Null(_game.Server.TimeMode);
        Assert.All(clients, x => Assert.Contains(_game.Events[x], evt => evt is AllPlayersDiedEvent));
    }

    [Fact]
    public async Task WhoLeft_DoesNothingOnTheTicks_AndComesBackInSync()
    {
        GameClient[] clients = await StartPairAsync();
        GameClient ana = clients[0];
        await clients[1].SubmitActionAsync(new WalkAction(South));
        await _game.SettleAsync(clients);
        await clients[1].LeaveAsync("Away");
        await _game.UntilAsync(() => ana.AwayPlayers.Count == 1, ana);

        await _game.TickAsync(ana);

        Assert.Equal(new Point(2, 1), PositionOf(ana, 1));
        Assert.Equal(1, ana.World.CurrentRound);

        GameClient back = await ReconnectAsync("Bo");
        await _game.TickAsync(ana, back);
        Assert.Equal(TimeMode.Continuous, back.World.TimeMode);
        await _game.AssertInSyncAsync(ana, back);
    }

    private async Task<GameClient> ReconnectAsync(string name)
    {
        GameClient client = _game.CreateClient();
        Assert.True((await _game.TryJoinAsync(client, name)).Joined);
        await _game.UntilAsync(() => client.World is not null, client);
        return client;
    }

    [Fact]
    public async Task WithoutALivingPlayerConnected_TheClockWaits_UntilOneComesBack()
    {
        GameClient[] clients = await StartPairAsync(world => Starve(world, 1), dedicated: true);
        await _game.TickAsync(clients);

        await clients[0].LeaveAsync("Away");
        await _game.UntilAsync(() => !_game.Clock.IsRunning, clients[1]);
        _game.Clock.Tick();
        await _game.SettleAsync(clients[1]);

        Assert.Equal(1, clients[1].World.CurrentRound);

        GameClient back = await ReconnectAsync("Ana");
        await _game.UntilAsync(() => _game.Clock.IsRunning, back, clients[1]);
        Assert.Equal(2, _game.Clock.Starts);
    }

    [Fact]
    public async Task Paused_NothingTicks_AndResumingStartsTheClockAgain()
    {
        GameClient[] clients = await StartAsync(new[] { "Ana" });

        await _game.Server.SetClockPausedAsync(true);
        _game.Clock.Tick();
        await _game.SettleAsync(clients);

        Assert.False(_game.Clock.IsRunning);
        Assert.Equal(0, clients[0].World.CurrentRound);
        Assert.Equal(TimeMode.Continuous, clients[0].World.TimeMode);

        await _game.Server.SetClockPausedAsync(false);

        Assert.True(_game.Clock.IsRunning);
        Assert.Equal(2, _game.Clock.Starts);
    }

    [Fact]
    public async Task LateTicks_AreDropped_InsteadOfCatchingUp()
    {
        BlockingLogger logger = new BlockingLogger();
        GameClient[] clients = await StartAsync(new[] { "Ana", "Bo" }, logger: logger);
        await clients[0].SubmitActionAsync(new WalkAction(new Point(1, 0)));
        await _game.SettleAsync(clients);

        //The invalid step is logged inside the tick, which keeps the loop busy while the clock goes on.
        _game.Clock.Tick();
        Assert.True(logger.Entered.Wait(GameTestHost.Timeout));
        for (int i = 0; i < 3; i++)
        {
            _game.Clock.Tick();
        }
        logger.Release.Set();
        await _game.SettleAsync(clients);

        Assert.Equal(1, clients[0].World.CurrentRound);
    }

    [Fact]
    public async Task AFailedTick_SendsWhatChanged_AndWaitsInTurnBasedTime()
    {
        GameClient[] clients = await StartPairAsync(world =>
        {
            world.CurrentMap.AddInhabitant(new FaultyWolf(Guid.NewGuid()), new Point(10, 10));
            world.Initialize();
        });
        await clients[0].SubmitActionAsync(new WalkAction(South));
        await _game.SettleAsync(clients);

        await _game.TickAsync(clients);

        Assert.False(_game.Clock.IsRunning);
        Assert.Equal(new Point(1, 2), PositionOf(clients[1], 0));
        Assert.All(clients, x => Assert.Equal(TimeMode.TurnBased, x.World.TimeMode));
        Assert.Single(clients, x => x.IsMyTurn);
        await _game.AssertInSyncAsync(clients);
    }

    [Theory]
    [InlineData(TimeMode.TurnBased)]
    [InlineData(TimeMode.Continuous)]
    public async Task SavedGame_ResumesInTheModeItWasSavedIn(TimeMode timeMode)
    {
        _game = new GameTestHost(timeMode: timeMode);
        await _game.StartGameAsync("Ana", "Bo");
        StateJsonSerializer json = new StateJsonSerializer(DemoContent.TypeNames);
        WorldState saved = json.DeserializeWorldCompressed(json.SerializeWorldCompressed(await _game.Server.CaptureSaveAsync()));
        await _game.DisposeAsync();

        //New games of this server start in the other mode: a saved one keeps its own.
        _game = new GameTestHost(timeMode: timeMode is TimeMode.Continuous ? TimeMode.TurnBased : TimeMode.Continuous);
        await _game.Server.LoadGameAsync(World.RestoreState(saved, DemoContent.CreateProperties()));
        GameClient[] clients = (await _game.StartGameAsync("Ana", "Bo")).ToArray();

        Assert.All(clients, x => Assert.Equal(timeMode, x.World.TimeMode));
        if (timeMode is TimeMode.Continuous)
            await _game.TickAsync(clients);
        Assert.Equal(timeMode is TimeMode.Continuous, _game.Clock.IsRunning);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task AClientThatStopsReading_DoesNotStopTheOthers_AndIsDisconnectedWhenItsQueueIsFull()
    {
        ConnectionSettings connection = GameTestHost.Connection with { MaxOutgoingQueueSize = 2000, Timeout = TimeSpan.FromMinutes(1) };
        GameClient[] clients = await StartAsync(new[] { "Ana", "Bo" }, connection: connection);
        GameClient ana = clients[0];
        _game.Recording.StallLastConnection();

        //A few hundred bytes a tick: it doesn't fill the queue at once.
        await _game.TickAsync(ana);
        Assert.Equal(1, ana.World.CurrentRound);
        for (int i = 0; i < 100 && !ana.AwayPlayers.Any(); i++)
        {
            await _game.TickAsync(ana);
        }
        await _game.UntilAsync(() => ana.AwayPlayers.Count == 1, ana);

        Assert.True(ana.World.CurrentRound > 1);
        await _game.AssertInSyncAsync(ana);
    }

    [Fact]
    public async Task AClientThatIsBehind_AppliesEveryUpdateInTurn_AndEndsInSync()
    {
        GameClient[] clients = await StartPairAsync();
        for (int i = 0; i < 5; i++)
        {
            await _game.TickAsync(clients[0]);
        }
        await _game.UntilAsync(() => CountWaiting<StateUpdate>(clients[1]) == _game.Server.Version);

        int applied = 0;
        while (clients[1].Update(new EventBag()))
        {
            applied++;
        }

        Assert.Equal(_game.Server.Version, applied);
        Assert.Equal(5, clients[1].World.CurrentRound);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task CatchingUp_OnlyVerifiesTheNewestUpdate_AndUpdateStopsAfterTheSnapshot()
    {
        GameClient[] clients = await StartPairAsync();
        GameClient ana = clients[0];
        GameClient bo = clients[1];
        bo.World.CurrentMap.MoveInhabitant(bo.World.Players[0], new Point(7, 7));
        for (int i = 0; i < 3; i++)
        {
            await _game.TickAsync(ana);
        }
        await _game.UntilAsync(() => CountWaiting<StateUpdate>(bo) == 3);

        Assert.True(bo.Update(new EventBag()));
        Assert.False(bo.IsWaitingForResync);
        Assert.True(bo.Update(new EventBag()));
        Assert.False(bo.IsWaitingForResync);
        Assert.True(bo.Update(new EventBag()));
        Assert.True(bo.IsWaitingForResync);

        //Updates that follow the snapshot wait for the next Update, once the screens were built for the new world.
        await _game.UntilAsync(() => CountWaiting<FullSnapshot>(bo) == 1);
        await _game.TickAsync(ana);
        await _game.UntilAsync(() => CountWaiting<StateUpdate>(bo) == 1);

        Assert.False(bo.Update(new EventBag()));
        Assert.Equal(3, bo.Version);
        Assert.True(bo.Update(new EventBag()));
        Assert.Equal(4, bo.Version);
        await _game.AssertInSyncAsync(ana, bo);
    }

    [Fact]
    public async Task VerificationInterval_OnlyTheFirstUpdateInItCarriesAHash_AndTheClientsStayInSync()
    {
        GameClient[] clients = await StartAsync(new[] { "Ana", "Bo" }, verificationInterval: TimeSpan.FromHours(1));
        GameClient bo = clients[1];
        for (int i = 0; i < 3; i++)
        {
            await _game.TickAsync(clients[0]);
        }
        await _game.UntilAsync(() => CountWaiting<StateUpdate>(bo) == 3);

        List<string> hashes = Waiting<StateUpdate>(bo).Select(x => x.Hash).ToList();

        Assert.NotNull(hashes[0]);
        Assert.All(hashes.Skip(1), Assert.Null);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task VerificationInterval_InTurnBasedTime_EveryUpdateCarriesAHash()
    {
        GameClient[] clients = await StartAsync(new[] { "Ana", "Bo" }, verificationInterval: TimeSpan.FromHours(1));
        await _game.TickAsync(clients[0]);
        await clients[0].SetTimeModeAsync(TimeMode.TurnBased);
        await _game.UntilAsync(() => CountWaiting<StateUpdate>(clients[1]) == 2);

        Assert.NotNull(Waiting<StateUpdate>(clients[1]).Last().Hash);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task SettingTheSpeed_EveryoneHasIt_ItIsTold_AndTheClockTicksAtItsInterval()
    {
        GameClient[] clients = await StartPairAsync();
        Assert.Equal(TimeSpan.FromMilliseconds(100), _game.Clock.Interval);

        await clients[1].SetSpeedAsync(3);
        await _game.UntilAsync(() => clients.All(x => x.World.Speed == 3), clients);

        Assert.True(_game.Clock.IsRunning);
        Assert.Equal(TimeSpan.FromMilliseconds(500), _game.Clock.Interval);
        GameSpeedChangedEvent told = Assert.Single(_game.Events[clients[0]].OfType<GameSpeedChangedEvent>());
        Assert.Equal(3, told.Speed);
        Assert.Equal(clients[1].World.Players[1].Id, told.ChangedBy.Id);
        await _game.TickAsync(clients);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task SettingTheSpeed_InTurnBasedTime_ChangesItForWhenTimeIsContinuousAgain()
    {
        GameClient[] clients = await StartPairAsync();
        await clients[0].SetTimeModeAsync(TimeMode.TurnBased);
        await _game.UntilAsync(() => clients.All(x => x.World.TimeMode is TimeMode.TurnBased), clients);

        await clients[0].SetSpeedAsync(2);
        await _game.UntilAsync(() => clients.All(x => x.World.Speed == 2), clients);
        Assert.False(_game.Clock.IsRunning);
        await clients[0].SetTimeModeAsync(TimeMode.Continuous);
        await _game.UntilAsync(() => _game.Clock.IsRunning, clients);

        Assert.Equal(TimeSpan.FromMilliseconds(250), _game.Clock.Interval);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task SavedGame_KeepsItsSpeed()
    {
        GameClient[] clients = await StartPairAsync();
        await clients[0].SetSpeedAsync(2);
        await _game.UntilAsync(() => clients.All(x => x.World.Speed == 2), clients);
        StateJsonSerializer json = new StateJsonSerializer(DemoContent.TypeNames);
        WorldState saved = json.DeserializeWorldCompressed(json.SerializeWorldCompressed(await _game.Server.CaptureSaveAsync()));
        await _game.DisposeAsync();

        _game = new GameTestHost(timeMode: TimeMode.Continuous);
        await _game.Server.LoadGameAsync(World.RestoreState(saved, DemoContent.CreateProperties()));
        clients = (await _game.StartGameAsync("Ana", "Bo")).ToArray();
        await _game.UntilAsync(() => _game.Clock.IsRunning, clients);

        Assert.All(clients, x => Assert.Equal(2, x.World.Speed));
        Assert.Equal(TimeSpan.FromMilliseconds(250), _game.Clock.Interval);
    }

    [Fact]
    public async Task WhileAPlayerPresents_TheTicksAreDropped()
    {
        GameClient[] clients = await StartPairAsync();
        //Its messages are handled in order, so once the speed changed the server knows it presents.
        await clients[1].SetPresentingAsync(true);
        await clients[1].SetSpeedAsync(2);
        await _game.UntilAsync(() => clients.All(x => x.World.Speed == 2), clients);
        int version = _game.Server.Version;

        await _game.TickAsync(clients);
        Assert.Equal(version, _game.Server.Version);

        await clients[1].SetPresentingAsync(false);
        await clients[1].SetSpeedAsync(1);
        await _game.UntilAsync(() => clients.All(x => x.World.Speed == 1), clients);
        await _game.TickAsync(clients);

        Assert.Equal(version + 2, _game.Server.Version);
        await _game.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task APlayerWhoLeavesWhilePresenting_DoesNotStopTheTicks()
    {
        GameClient[] clients = await StartAsync(new[] { "Ana", "Bo", "Cy" });
        await clients[2].SetPresentingAsync(true);
        await clients[2].SetSpeedAsync(2);
        await _game.UntilAsync(() => clients.All(x => x.World.Speed == 2), clients);

        await clients[2].LeaveAsync("bye");
        await _game.UntilAsync(() => clients[0].AwayPlayers.Count == 1, clients[0], clients[1]);
        int version = _game.Server.Version;
        await _game.TickAsync(clients[0], clients[1]);

        Assert.True(_game.Server.Version > version);
    }

    private static List<T> Waiting<T>(GameClient client)
    {
        FieldInfo incoming = typeof(GameClient).GetField("_incoming", BindingFlags.Instance | BindingFlags.NonPublic);
        return ((IEnumerable)incoming.GetValue(client)).OfType<T>().ToList();
    }

    private class BlockingLogger : Logger
    {
        public ManualResetEventSlim Entered { get; } = new ManualResetEventSlim();
        public ManualResetEventSlim Release { get; } = new ManualResetEventSlim();

        public void Log(LogLevel level, string message)
        {
            if (!message.Contains("failed with result"))
                return;

            Entered.Set();
            Release.Wait(GameTestHost.Timeout);
        }
    }
}
