using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Characters.Creation;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Multiplayer.Client;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Saves;
using ConsoleRoguelike.Multiplayer.Serialization;
using ConsoleRoguelike.Networking.Client;
using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Networking.Discovery;
using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Networking.Transports;
using ConsoleRoguelike.Shared.Logging;
using System.Net;

namespace ConsoleRoguelike.Server.Tests;

/// <summary>
/// The dedicated server on free ports of this computer, with players joining over TCP as the game's clients do, and the console
/// commands run as the console would.
/// </summary>
public class DedicatedServerTests : IAsyncLifetime
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private readonly string _savesDirectory = Path.Combine(Path.GetTempPath(), "ConsoleRoguelikeServer-" + Guid.NewGuid().ToString("N"));
    private readonly List<GameClient> _clients = new List<GameClient>();
    private readonly List<DedicatedServer> _servers = new List<DedicatedServer>();
    private readonly StringWriter _output = new StringWriter();

    public Task InitializeAsync()
    {
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        foreach (GameClient client in _clients)
        {
            await client.DisposeAsync();
        }
        foreach (DedicatedServer server in _servers)
        {
            await server.DisposeAsync();
        }
        if (Directory.Exists(_savesDirectory))
            Directory.Delete(_savesDirectory, true);
    }

    private async Task<DedicatedServer> StartAsync(ServerOptions options = null)
    {
        options ??= new ServerOptions();
        DedicatedServer server = new DedicatedServer(options with { Port = 0, LanPort = 0, SavesDirectory = _savesDirectory }, new NullLogger(), _output);
        _servers.Add(server);
        await server.StartAsync();
        return server;
    }

    private GameClient CreateClient(DedicatedServer server)
    {
        GameClient client = new GameClient(new TcpTransport("127.0.0.1", server.Port), new ConnectionSettings(), new GameTypeNames(typeof(Hero).Assembly), new WorldGenerator().CreateWorldProperties());
        _clients.Add(client);
        return client;
    }

    private async Task UntilAsync(DedicatedServer server, Func<bool> condition, params GameClient[] clients)
    {
        DateTime limit = DateTime.UtcNow + Timeout;
        while (true)
        {
            server.Update();
            foreach (GameClient client in clients)
            {
                while (client.Update(new EventBag()))
                {
                }
            }
            if (condition())
            {
                //What the condition waited for may have happened after the last update, so it isn't written yet.
                server.Update();
                return;
            }
            if (DateTime.UtcNow > limit)
                throw new TimeoutException("The condition didn't hold in time");
            await Task.Delay(10);
        }
    }

    private Task<JoinResult> JoinAsync(GameClient client, string name)
    {
        return client.JoinAsync(name, DedicatedServer.BuildFingerprint).WaitAsync(Timeout);
    }

    private async Task<GameClient> JoinFirstAsync(DedicatedServer server, string name = "Ana")
    {
        GameClient client = CreateClient(server);
        Assert.True((await JoinAsync(client, name)).Joined);
        await UntilAsync(server, () => client.Lobby?.Players.Any(x => x.Name == name) == true, client);
        return client;
    }

    private async Task<GameClient> JoinAcceptedAsync(DedicatedServer server, string name)
    {
        GameClient client = CreateClient(server);
        Task<JoinResult> joining = JoinAsync(client, name);
        await UntilAsync(server, () => server.JoinRequests.Pending.Any(x => x.Request.PlayerName == name));
        int number = server.JoinRequests.Pending.ToList().FindIndex(x => x.Request.PlayerName == name) + 1;
        Assert.True(await server.ExecuteAsync($"accept {number}"));
        Assert.True((await joining).Joined);
        await UntilAsync(server, () => client.Lobby?.Players.Any(x => x.Name == name) == true, client);
        return client;
    }

    private string Output => _output.ToString();

    private async Task CreateCharacterAsync(DedicatedServer server, GameClient client, string name)
    {
        Assert.True(await client.SubmitCharacterAsync(1, client.Lobby.CatalogSeed.Value, new CharacterBuild(name, new(), new(), new())));
        await UntilAsync(server, () => client.CharacterChoice?.RequestId == 1, client);
        Assert.Null(client.CharacterChoice.Error);
    }

    [Fact]
    public async Task Start_SaysWhereItListens()
    {
        DedicatedServer server = await StartAsync();

        Assert.True(server.Port > 0);
        Assert.NotNull(server.LanPort);
        Assert.Contains($"Listening on TCP port {server.Port}", Output);
        Assert.Contains($"Announced in the local network on UDP port {server.LanPort} as 'Dedicated server'", Output);
        Assert.Contains("Players asking to join wait for accept, reject or ban.", Output);
    }

    [Fact]
    public async Task WithoutLan_ItIsNotAnnounced()
    {
        DedicatedServer server = await StartAsync(new ServerOptions { AnnounceOnLan = false });

        Assert.Null(server.LanPort);
        Assert.DoesNotContain("Announced", Output);
    }

    [Fact]
    public async Task Game_IsAnnouncedInTheLocalNetworkWithItsName()
    {
        DedicatedServer server = await StartAsync(new ServerOptions { Name = "Friday games" });
        await using LanGameFinder finder = new LanGameFinder(new DiscoverySettings { SearchInterval = TimeSpan.FromMilliseconds(50) }, new List<IPEndPoint> { new IPEndPoint(IPAddress.Loopback, server.LanPort.Value) });

        finder.Start();
        await UntilAsync(server, () => finder.Games.Count == 1);

        GameAnnouncement announcement = finder.Games[0].Announcement;
        Assert.Equal("Friday games", announcement.Name);
        Assert.Equal(server.Port, announcement.TcpPort);
        Assert.Equal(DedicatedServer.BuildFingerprint, announcement.BuildFingerprint);
        Assert.Equal(0, announcement.Players);
        Assert.True(announcement.InLobby);
    }

    [Fact]
    public async Task FirstPlayer_JoinsWithoutAsking_AndLeadsTheLobby()
    {
        DedicatedServer server = await StartAsync();

        GameClient ana = await JoinFirstAsync(server);

        Assert.True(ana.Lobby.Players.Single().IsHost);
        Assert.Contains("Ana joined.", Output);
        Assert.Contains("Ana leads the lobby.", Output);
    }

    [Fact]
    public async Task NextPlayers_AskTheConsole_WhichAcceptsRejectsOrBans()
    {
        DedicatedServer server = await StartAsync();
        await JoinFirstAsync(server);

        GameClient bo = await JoinAcceptedAsync(server, "Bo");
        Assert.Contains("Bo (127.0.0.1) asks to join: accept 1, reject 1 or ban 1.", Output);
        Assert.Contains("Bo (127.0.0.1) was accepted.", Output);
        Assert.Contains("Bo joined.", Output);

        Task<JoinResult> cy = JoinAsync(CreateClient(server), "Cy");
        await UntilAsync(server, () => server.JoinRequests.Pending.Count == 1);
        await server.ExecuteAsync("reject");
        Assert.Equal(RejectionReason.Declined, (await cy).RejectionReason);

        Task<JoinResult> dan = JoinAsync(CreateClient(server), "Dan");
        await UntilAsync(server, () => server.JoinRequests.Pending.Count == 1);
        await server.ExecuteAsync("ban 1");
        Assert.Equal(RejectionReason.Banned, (await dan).RejectionReason);
        await server.ExecuteAsync("bans");
        Assert.Contains("Banned: 127.0.0.1", Output);
        Assert.True(File.Exists(Path.Combine(_savesDirectory, "bans.json")));

        await server.ExecuteAsync("unban 127.0.0.1");
        Assert.Contains("127.0.0.1 isn't banned any more.", Output);
        Assert.NotNull(bo.Lobby);
    }

    [Fact]
    public async Task Requests_WithAWrongNumber_SayWhy()
    {
        DedicatedServer server = await StartAsync();
        await JoinFirstAsync(server);

        await server.ExecuteAsync("accept");
        Assert.Contains("Nobody is asking to join.", Output);

        Task<JoinResult> bo = JoinAsync(CreateClient(server), "Bo");
        await UntilAsync(server, () => server.JoinRequests.Pending.Count == 1);
        await server.ExecuteAsync("accept 2");
        await server.ExecuteAsync("requests");

        Assert.Contains("Write a number from 1 to 1.", Output);
        Assert.Contains("1. Bo (127.0.0.1)", Output);
        Assert.False(bo.IsCompleted);
    }

    [Fact]
    public async Task AcceptEveryone_LetsInAllButTheBanned()
    {
        Directory.CreateDirectory(_savesDirectory);
        File.WriteAllText(Path.Combine(_savesDirectory, "bans.json"), "[\"10.9.9.9\"]");
        DedicatedServer server = await StartAsync(new ServerOptions { AcceptEveryone = true });
        await JoinFirstAsync(server);

        GameClient bo = await JoinFirstAsync(server, "Bo");

        Assert.Null(server.JoinRequests);
        Assert.Equal(2, bo.Lobby.Players.Count);
        Assert.Contains("Everyone who isn't banned joins without asking.", Output);
        await server.ExecuteAsync("bans");
        Assert.Contains("Banned: 10.9.9.9", Output);
    }

    [Fact]
    public async Task LeaderLeaving_TheNextPlayerLeads_AndStartsTheGame()
    {
        DedicatedServer server = await StartAsync(new ServerOptions { AcceptEveryone = true });
        GameClient ana = await JoinFirstAsync(server);
        GameClient bo = await JoinFirstAsync(server, "Bo");

        await ana.DisposeAsync();
        await UntilAsync(server, () => bo.Lobby.Players.Count == 1 && bo.Lobby.Players[0].IsHost, bo);
        await CreateCharacterAsync(server, bo, "Bo");
        await bo.StartGameAsync();
        await UntilAsync(server, () => bo.World is not null, bo);

        Assert.Contains("Ana left.", Output);
        Assert.Contains("Bo leads the lobby.", Output);
        Assert.Contains("The game started.", Output);
    }

    [Fact]
    public async Task Save_DuringAGame_WritesASave_ThatTheServerCanPlayAgain()
    {
        DedicatedServer server = await StartAsync(new ServerOptions { AcceptEveryone = true });
        GameClient ana = await JoinFirstAsync(server);
        await CreateCharacterAsync(server, ana, "Lantern");
        await ana.StartGameAsync();
        await UntilAsync(server, () => ana.World is not null, ana);
        Guid heroId = ana.Hero.Id;
        Point position = ana.World.CurrentMap.GetInhabitantPosition(ana.Hero);

        await server.ExecuteAsync("save Camp");
        await server.ExecuteAsync("saves");
        Assert.Contains("Saved as 'Camp'.", Output);
        Assert.Contains("  Camp  ", Output);
        await server.DisposeAsync();

        DedicatedServer loaded = await StartAsync(new ServerOptions { AcceptEveryone = true, LoadSave = "camp" });
        Assert.Contains("Playing the save 'camp' with the original party: Lantern.", Output);
        GameClient again = await JoinFirstAsync(loaded);
        await again.StartGameAsync();
        await UntilAsync(loaded, () => again.World is not null, again);

        Assert.Equal(heroId, again.Hero.Id);
        Assert.Equal(position, again.World.CurrentMap.GetInhabitantPosition(again.Hero));
    }

    [Fact]
    public async Task SavedLobby_RemembersTheLastCharacter_AndLetsANewPlayerClaimAFreeOne()
    {
        DedicatedServer server = await StartAsync(new ServerOptions { AcceptEveryone = true });
        GameClient ana = await JoinFirstAsync(server);
        GameClient bo = await JoinFirstAsync(server, "Bo");
        await CreateCharacterAsync(server, ana, "Lantern");
        await CreateCharacterAsync(server, bo, "Flint");
        await bo.SetReadyAsync(true);
        await UntilAsync(server, () => ana.Lobby.Players.Any(x => x.Name == "Bo" && x.Ready), ana, bo);
        await ana.StartGameAsync();
        await UntilAsync(server, () => ana.World is not null && bo.World is not null, ana, bo);
        Guid lantern = ana.Hero.Id;
        Guid flint = bo.Hero.Id;
        await server.ExecuteAsync("save Party");
        await server.DisposeAsync();

        DedicatedServer loaded = await StartAsync(new ServerOptions { AcceptEveryone = true, LoadSave = "Party" });
        GameClient returning = await JoinFirstAsync(loaded, "Bo");
        GameClient newcomer = await JoinFirstAsync(loaded, "Cy");
        Assert.Equal(flint, returning.Lobby.Players.Single(x => x.Name == "Bo").CharacterId);
        Assert.Null(newcomer.Lobby.CatalogSeed);

        await newcomer.SubmitCharacterAsync(1, 0, new CharacterBuild("Extra", new(), new(), new()));
        await UntilAsync(loaded, () => newcomer.CharacterChoice?.RequestId == 1, newcomer);
        Assert.NotNull(newcomer.CharacterChoice.Error);
        await newcomer.SelectCharacterAsync(2, flint);
        await UntilAsync(loaded, () => newcomer.CharacterChoice?.RequestId == 2, newcomer);
        Assert.Equal(CharacterChoiceError.CharacterUnavailable, newcomer.CharacterChoice.Error);

        await newcomer.SelectCharacterAsync(3, lantern);
        await UntilAsync(loaded, () => newcomer.CharacterChoice?.RequestId == 3, returning, newcomer);
        Assert.Null(newcomer.CharacterChoice.Error);
        await newcomer.SetReadyAsync(true);
        await UntilAsync(loaded, () => returning.Lobby.Players.Any(x => x.Name == "Cy" && x.Ready), returning, newcomer);
        await returning.StartGameAsync();
        await UntilAsync(loaded, () => returning.World is not null && newcomer.World is not null, returning, newcomer);

        Assert.Equal(flint, returning.Hero.Id);
        Assert.Equal(lantern, newcomer.Hero.Id);
        Assert.Equal(2, newcomer.World.Players.Count);
    }

    [Fact]
    public async Task Save_WithoutAGame_OrWithAUsedName_SaysWhy()
    {
        DedicatedServer server = await StartAsync(new ServerOptions { AcceptEveryone = true });

        await server.ExecuteAsync("save Camp");
        Assert.Contains("There is no game to save", Output);

        GameClient ana = await JoinFirstAsync(server);
        await CreateCharacterAsync(server, ana, "Ana");
        await ana.StartGameAsync();
        await UntilAsync(server, () => ana.World is not null, ana);
        await server.ExecuteAsync("save Camp");
        await server.ExecuteAsync("save camp");
        await server.ExecuteAsync("save");

        Assert.Contains("There is already a save called 'camp'", Output);
        Assert.Contains("Write a name for the save", Output);
    }

    [Fact]
    public async Task LoadingASaveThatDoesNotExist_Fails()
    {
        DedicatedServer server = new DedicatedServer(new ServerOptions { Port = 0, LanPort = 0, SavesDirectory = _savesDirectory, LoadSave = "Nothing" }, new NullLogger(), _output);
        _servers.Add(server);

        SaveGameException exception = await Assert.ThrowsAsync<SaveGameException>(server.StartAsync);

        Assert.StartsWith("There is no save called 'Nothing'", exception.Message);
    }

    [Fact]
    public async Task Status_ListsThePlayers()
    {
        DedicatedServer server = await StartAsync(new ServerOptions { AcceptEveryone = true });
        await server.ExecuteAsync("status");
        Assert.Contains("Nobody is here.", Output);

        await JoinFirstAsync(server);
        await JoinFirstAsync(server, "Bo");
        await server.ExecuteAsync("status");

        Assert.Contains($"TCP port {server.Port}", Output);
        Assert.Contains("In the lobby.", Output);
        Assert.Contains("  Ana: leads the lobby", Output);
        Assert.Contains("  Bo: not ready", Output);
    }

    [Fact]
    public async Task Commands_HelpUnknownAndStop()
    {
        DedicatedServer server = await StartAsync();

        Assert.True(await server.ExecuteAsync("help"));
        Assert.True(await server.ExecuteAsync("dance"));
        Assert.True(await server.ExecuteAsync("   "));

        Assert.Contains("save NAME", Output);
        Assert.Contains("Unknown command 'dance'. Write help for the list.", Output);
        Assert.False(await server.ExecuteAsync("stop"));
        Assert.False(await server.ExecuteAsync("QUIT"));
    }

    [Fact]
    public async Task Stopping_DisconnectsThePlayers_TellingWhy()
    {
        DedicatedServer server = await StartAsync(new ServerOptions { AcceptEveryone = true });
        GameClient ana = await JoinFirstAsync(server);

        await server.DisposeAsync();
        await server.DisposeAsync();
        await UntilAsync(server, () => ana.Disconnection is not null, ana);

        Assert.Equal("The server is shutting down", ana.Disconnection.Detail);
    }

    [Fact]
    public async Task WaitingForTheLiving_SavedFromTheConsole_StartsAgainOnlyWithALivingCharacter()
    {
        World world = new WorldGenerator().Generate(new List<string> { "Lantern", "Flint" });
        Guid lantern = world.Players[0].Id;
        Guid flint = world.Players[1].Id;
        world.Players[0].Die(world, new EventBag());
        WorldState state = world.CaptureState() with { PlayerCharacters = new Dictionary<string, Guid> { ["Ana"] = lantern, ["Bo"] = flint } };
        SaveGameFolder saves = new SaveGameFolder(_savesDirectory, new StateJsonSerializer(new GameTypeNames(typeof(Hero).Assembly)), DedicatedServer.BuildFingerprint);
        saves.Save("Fallen", false, "Ana", new List<string> { "Lantern", "Flint" }, state);

        DedicatedServer server = await StartAsync(new ServerOptions { AcceptEveryone = true, LoadSave = "Fallen" });
        GameClient ana = await JoinFirstAsync(server);
        GameClient bo = await JoinFirstAsync(server, "Bo");
        await bo.SetReadyAsync(true);
        await UntilAsync(server, () => ana.Lobby.Players.Any(x => x.Name == "Bo" && x.Ready), ana, bo);
        await ana.StartGameAsync();
        await UntilAsync(server, () => ana.World is not null && bo.World is not null, ana, bo);
        await bo.DisposeAsync();
        await UntilAsync(server, () => ana.AwayPlayers.Any() && Output.Contains("Bo left"), ana);
        int round = ana.World.CurrentRound;
        await server.ExecuteAsync("save Waiting");
        Assert.Equal(round, ana.World.CurrentRound);
        await server.DisposeAsync();

        DedicatedServer loaded = await StartAsync(new ServerOptions { AcceptEveryone = true, LoadSave = "Waiting" });
        GameClient again = await JoinFirstAsync(loaded);
        await again.StartGameAsync();
        await UntilAsync(loaded, () => again.CharacterChoice is { RequestId: 0 }, again);
        Assert.Equal(CharacterChoiceError.NoLivingCharacter, again.CharacterChoice.Error);

        await again.SelectCharacterAsync(1, flint);
        await UntilAsync(loaded, () => again.CharacterChoice?.RequestId == 1, again);
        await again.StartGameAsync();
        await UntilAsync(loaded, () => again.World is not null && again.IsMyTurn, again);
        Assert.Equal(flint, again.Hero.Id);
        Assert.Equal(round, again.World.CurrentRound);
    }

    [Fact]
    public async Task ContinuousTime_IsInTheStatus_AndASaveResumesInIt()
    {
        DedicatedServer server = await StartAsync(new ServerOptions { AcceptEveryone = true });
        GameClient ana = await JoinFirstAsync(server);
        await CreateCharacterAsync(server, ana, "Lantern");
        await ana.StartGameAsync();
        await UntilAsync(server, () => ana.World is not null, ana);
        await ana.SetTimeModeAsync(TimeMode.TurnBased);
        await UntilAsync(server, () => ana.World.TimeMode is TimeMode.TurnBased, ana);
        await server.ExecuteAsync("status");
        Assert.Contains("A game is being played in turn-based time.", Output);

        await ana.SetTimeModeAsync(TimeMode.Continuous);
        await UntilAsync(server, () => ana.World.TimeMode is TimeMode.Continuous && ana.World.CurrentRound > 0, ana);
        await server.ExecuteAsync("status");
        Assert.Contains("A game is being played in continuous time.", Output);
        await server.ExecuteAsync("save Running");
        await server.DisposeAsync();

        DedicatedServer loaded = await StartAsync(new ServerOptions { AcceptEveryone = true, LoadSave = "Running" });
        GameClient again = await JoinFirstAsync(loaded);
        await again.StartGameAsync();
        await UntilAsync(loaded, () => again.World is not null, again);
        int round = again.World.CurrentRound;

        Assert.Equal(TimeMode.Continuous, again.World.TimeMode);
        await UntilAsync(loaded, () => again.World.CurrentRound > round, again);
    }
}
