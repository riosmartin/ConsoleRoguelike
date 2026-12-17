using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.Multiplayer.Client;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Networking.Client;
using ConsoleRoguelike.Networking.Messages;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

/// <summary>
/// A <see cref="Multiplayer.Server.GameServer"/> playing a saved world: Ana, Bo and Cy were saved, and Ana and Bo come back.
/// </summary>
public class GameServerSavedGameTests : IAsyncDisposable
{
    private readonly RecordingApprover _host = new RecordingApprover();
    private GameTestHost _game;
    private WorldState _saved;

    public GameServerSavedGameTests()
    {
        _game = new GameTestHost(hostApprover: _host);
    }

    public ValueTask DisposeAsync()
    {
        return _game.DisposeAsync();
    }

    private async Task LoadAsync(Action<World> customize = null)
    {
        World original = TestGames.CreateWorld(new List<string> { "Ana", "Bo", "Cy" }, customize);
        _saved = original.CaptureState();
        await _game.Server.LoadGameAsync(World.RestoreState(_saved, DemoContent.CreateProperties()));
    }

    private static void StarveEveryone(World world)
    {
        foreach (PlayerCharacter player in world.Players)
        {
            player.AlterResourceCurrentValue(CharacterResource.Food, -100, new EventBag());
            player.AlterResourceCurrentValue(CharacterResource.Hp, -99, new EventBag());
        }
    }

    private Guid SavedId(string name)
    {
        return World.RestoreState(_saved, DemoContent.CreateProperties()).Players.Single(x => x.Name == name).Id;
    }

    private async Task<List<GameClient>> StartAsync(params string[] names)
    {
        List<GameClient> clients = await _game.StartGameAsync(names);
        await _game.SettleAsync(clients.ToArray());
        return clients;
    }

    [Fact]
    public async Task Lobby_OnlyTheSavedPlayersCanJoin()
    {
        await LoadAsync();
        await _game.JoinAsync("Ana");

        JoinResult stranger = await _game.TryJoinAsync(_game.CreateClient(), "Dan");
        JoinResult bo = await _game.TryJoinAsync(_game.CreateClient(), "bo");

        Assert.Equal(RejectionReason.GameAlreadyStarted, stranger.RejectionReason);
        Assert.True(bo.Joined);
    }

    [Fact]
    public async Task Start_EachPlayerGetsTheCharacterWithItsName_AndTheOthersAreAway()
    {
        await LoadAsync();

        List<GameClient> clients = await StartAsync("Ana", "Bo");
        GameClient ana = clients[0];

        Assert.Equal(SavedId("Ana"), ana.Hero.Id);
        Assert.Equal(SavedId("Bo"), clients[1].Hero.Id);
        Assert.Equal(new[] { "Ana", "Bo", "Cy" }, ana.World.Players.Select(x => x.Name));
        GamePlayer cy = ana.Players.Single(x => x.Name == "Cy");
        Assert.Equal(SavedId("Cy"), cy.CharacterId);
        Assert.False(cy.Connected);
        Assert.Contains(cy.PlayerId, ana.AwayPlayers);
        Assert.Contains(_game.Server.Lobby.Players, x => x.Name == "Cy" && !x.Connected);
        await _game.AssertInSyncAsync(clients.ToArray());
    }

    [Fact]
    public async Task Start_TheWorldIsTheSavedOne()
    {
        await LoadAsync(world => world.CurrentMap.MoveInhabitant(world.Players[1], new Point(9, 9)));

        List<GameClient> clients = await StartAsync("Ana", "Bo");

        Assert.Equal(new Point(9, 9), clients[0].World.CurrentMap.GetInhabitantPosition(clients[0].World.Players[1]));
    }

    [Fact]
    public async Task AwayCharacters_PassTheirTurns()
    {
        await LoadAsync();
        List<GameClient> clients = await StartAsync("Ana", "Bo");
        GameClient[] everyone = clients.ToArray();
        List<string> turns = new List<string>();

        for (int i = 0; i < 4; i++)
        {
            await _game.UntilAsync(() => clients.Any(x => x.IsMyTurn), everyone);
            GameClient current = GameTestHost.Current(clients);
            turns.Add(current.Hero.Name);
            Assert.True(await current.SubmitActionAsync(new PassAction()));
            await _game.UntilAsync(() => !current.IsActionPending, everyone);
            await _game.SettleAsync(everyone);
        }

        Assert.Equal(new[] { "Ana", "Bo", "Ana", "Bo" }, turns);
    }

    [Fact]
    public async Task AbsentPlayer_JoiningLater_IsAskedForAndGetsItsCharacter()
    {
        await LoadAsync();
        List<GameClient> clients = await StartAsync("Ana", "Bo");

        GameClient cy = _game.CreateClient();
        Assert.True((await _game.TryJoinAsync(cy, "Cy")).Joined);
        await _game.UntilAsync(() => cy.World is not null, cy);

        Assert.Contains(_host.Requests, x => x.PlayerName == "Cy");
        Assert.Equal(SavedId("Cy"), cy.Hero.Id);
        await _game.UntilAsync(() => clients[0].AwayPlayers.Count == 0, clients[0]);
    }

    [Fact]
    public async Task AfterEveryoneDies_TheNextGameIsANewWorld()
    {
        await LoadAsync(world =>
        {
            StarveEveryone(world);
            //With Cy alive and away the game would wait for them instead of ending.
            world.Players[2].Die(world, new EventBag());
        });
        List<GameClient> clients = await StartAsync("Ana", "Bo");
        GameClient[] everyone = clients.ToArray();

        for (int i = 0; i < 2; i++)
        {
            await _game.UntilAsync(() => clients.Any(x => x.IsMyTurn), everyone);
            GameClient current = GameTestHost.Current(clients);
            Assert.True(await current.SubmitActionAsync(new PassAction()));
            await _game.UntilAsync(() => !current.IsActionPending, everyone);
        }
        await _game.UntilAsync(() => clients.All(x => x.Lobby.InGame == false && x.World is null), everyone);
        Assert.Equal(new[] { "Ana", "Bo" }, _game.Server.Lobby.Players.Select(x => x.Name));

        await clients[1].SetReadyAsync(true);
        await _game.UntilAsync(() => _game.Server.Lobby.Players.All(x => x.IsHost || x.Ready));
        await clients[0].StartGameAsync();
        await _game.UntilAsync(() => clients.All(x => x.World is not null), everyone);

        Assert.Equal(new[] { "Ana", "Bo" }, clients[0].World.Players.Select(x => x.Name));
        Assert.NotEqual(SavedId("Ana"), clients[0].Hero.Id);
    }

    [Fact]
    public async Task LoadGame_DuringAGame_IsRefused()
    {
        await StartAsync("Ana");

        await Assert.ThrowsAsync<InvalidOperationException>(() => _game.Server.LoadGameAsync(TestGames.CreateWorld(new List<string> { "Ana" })));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _game.Server.LoadGameAsync(null));
    }

    [Fact]
    public async Task EveryoneWhoCameBackDying_WhileAnotherLivesAway_TheGameWaitsForThem()
    {
        await LoadAsync(StarveEveryone);
        List<GameClient> clients = await StartAsync("Ana", "Bo");
        GameClient[] everyone = clients.ToArray();

        for (int i = 0; i < 2; i++)
        {
            await _game.UntilAsync(() => clients.Any(x => x.IsMyTurn), everyone);
            GameClient current = GameTestHost.Current(clients);
            Assert.True(await current.SubmitActionAsync(new PassAction()));
            await _game.UntilAsync(() => !current.IsActionPending, everyone);
            await _game.SettleAsync(everyone);
        }

        Assert.True(clients[0].Lobby.InGame);
        Assert.False(clients[0].World.Players.Single(x => x.Name == "Cy").IsDead);

        GameClient cy = _game.CreateClient();
        Assert.True((await _game.TryJoinAsync(cy, "Cy")).Joined);
        await _game.UntilAsync(() => cy.World is not null && cy.IsMyTurn, cy);
    }

    [Fact]
    public async Task Start_WithoutALivingCharacter_IsRefused_UntilSomeoneHasOne()
    {
        await LoadAsync(world => world.Players[0].Die(world, new EventBag()));
        GameClient ana = await _game.JoinAsync("Ana");

        await ana.StartGameAsync();
        await _game.UntilAsync(() => ana.CharacterChoice is { RequestId: 0 }, ana);
        Assert.Equal(CharacterChoiceError.NoLivingCharacter, ana.CharacterChoice.Error);
        Assert.Null(ana.World);

        GameClient bo = await _game.JoinAsync("Bo");
        await bo.SetReadyAsync(true);
        await _game.UntilAsync(() => _game.Server.Lobby.Players.All(x => x.IsHost || x.Ready), ana, bo);
        await ana.StartGameAsync();
        await _game.UntilAsync(() => ana.World is not null && bo.World is not null, ana, bo);
    }
}
