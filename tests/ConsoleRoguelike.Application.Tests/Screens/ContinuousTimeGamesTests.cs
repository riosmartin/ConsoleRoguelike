using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Multiplayer.Client;
using ConsoleRoguelike.Multiplayer.Serialization;
using ConsoleRoguelike.Multiplayer.Server;
using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Networking.Server;
using ConsoleRoguelike.Networking.Transports;
using ConsoleRoguelike.Shared.Logging;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens;

/// <summary>
/// Five random games in generated worlds through a server, a client and the screens, whose updates arrive in bursts, as to a
/// client that fell behind: they are applied and presented one after the other, with travels and switches, and stay in sync.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class ContinuousTimeGamesTests
{
    private const int Games = 5;
    private const int Bursts = 25;
    private static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(16);
    private static readonly Point[] Directions = { new Point(0, -1), new Point(1, 0), new Point(0, 1), new Point(-1, 0) };
    private static readonly Keys[] RandomKeys = { Keys.W, Keys.A, Keys.S, Keys.D, Keys.Space, Keys.I, Keys.Q, Keys.LeftShift, Keys.F, Keys.Escape };

    public static TheoryData<int> Seeds
    {
        get
        {
            TheoryData<int> data = new TheoryData<int>();
            for (int seed = 0; seed < Games; seed++)
            {
                data.Add(seed);
            }
            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public async Task BurstsOfUpdates_ArePresentedInTurn_AndStayInSync(int seed)
    {
        Random random = new Random(seed);
        HeadlessGameHost.Start();
        WorldGenerator generator = new WorldGenerator();
        GameTypeNames typeNames = new GameTypeNames(typeof(Hero).Assembly);
        ManualTickClock clock = new ManualTickClock();
        InMemoryTransport transport = new InMemoryTransport();
        ProblemLogger clientLog = new ProblemLogger();
        await using GameServer server = new GameServer(transport, new GameServerSettings("build"), names =>
        {
            World world = generator.Generate(names);
            //Next to an exit, so some games travel.
            TileMap map = world.CurrentMap;
            Point exit = map.Transitions.First(x => x.Value.DestinationMap != map).Key;
            Point beside = Directions.Select(x => exit + x).First(x => map.IsWalkable(x) && !map.IsOccupied(x));
            map.MoveInhabitant(world.Players[1], beside);
            world.UpdateVisibility();
            return world;
        }, typeNames, new AcceptEveryoneApprover(), new NullLogger(), clock);
        server.Start();
        await using GameClient ana = new GameClient(transport, new ConnectionSettings(), typeNames, generator.CreateWorldProperties(), clientLog);
        await using GameClient bo = new GameClient(transport, new ConnectionSettings(), typeNames, generator.CreateWorldProperties(), new NullLogger());
        Assert.True((await ana.JoinAsync("Ana", "build")).Joined);
        Assert.True((await bo.JoinAsync("Bo", "build")).Joined);
        void Poll()
        {
            ana.Update(new EventBag());
            bo.Update(new EventBag());
        }
        Polling.Until(() => ana.Lobby?.Players.Count == 2, Poll, "the lobby");
        await bo.SetReadyAsync(true);
        Polling.Until(() => ana.Lobby.Players.Any(x => !x.IsHost && x.Ready), Poll, "both ready");
        await ana.StartGameAsync();
        Polling.Until(() => ana.World is not null && bo.World is not null, Poll, "the world");

        NetworkGameSession session = new NetworkGameSession(ana);
        RootScreen root = GameScreens.Create(session, PlayerRole.Host);
        int replacements = 0;
        root.OnWorldReplacedSignal += () => replacements++;
        Point exitStep = Directions.First(x => bo.World.CurrentMap.GetTransitionAt(bo.World.CurrentMap.GetInhabitantPosition(bo.Hero) + x) is not null);

        TileMap startingMap = root.World.CurrentMap;
        bool travelled = false;
        for (int burst = 0; burst < Bursts && !root.World.AllPlayersDead; burst++)
        {
            //Until the party travels nobody switches, so Bo can always take the exit.
            if (!travelled && burst >= 2 + seed)
                await bo.SubmitActionAsync(new WalkAction(exitStep));
            else if (travelled && random.Next(5) == 0)
                session.SetTimeMode(session.IsContinuous() ? TimeMode.TurnBased : TimeMode.Continuous);
            else if (random.Next(3) > 0)
                root.ProcessKeyboard(KeyboardInput.Press(RandomKeys[random.Next(RandomKeys.Length)]));

            //Nothing is updated during the burst.
            int ticks = random.Next(1, 5);
            for (int i = 0; i < ticks; i++)
            {
                //Running something on the server's loop waits for what it had.
                await server.SetClockPausedAsync(false);
                clock.Tick();
                await server.SetClockPausedAsync(false);
            }

            int version = server.Version;
            Polling.Until(() => (ana.Version >= version && !root.EventPresentationEngine.IsPresenting && bo.Version >= version) || replacements > 0, () =>
            {
                root.MainScreen.Update(Frame);
                while (bo.Update(new EventBag()))
                {
                }
            }, "catching up");
            Assert.Equal(0, replacements);
            Assert.False(ana.IsWaitingForResync);
            travelled |= root.World.CurrentMap != startingMap;
        }

        Assert.True(travelled, "The party never travelled");
        Assert.Empty(clientLog.Problems);
        root.DetachFromSession();
        session.Dispose();
    }

    private class ProblemLogger : Logger
    {
        public List<string> Problems { get; } = new List<string>();

        public void Log(LogLevel level, string message)
        {
            if (level is not LogLevel.Info)
                Problems.Add(message);
        }
    }
}
