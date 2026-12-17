using ConsoleRoguelike.Multiplayer.Client;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Server;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

/// <summary>
/// A <see cref="GameServer"/> run as a dedicated server: the host only leads the lobby, and the game goes on without it.
/// </summary>
public class GameServerDedicatedTests : IAsyncDisposable
{
    private readonly GameTestHost _game = new GameTestHost(dedicated: true);

    public ValueTask DisposeAsync()
    {
        return _game.DisposeAsync();
    }

    private async Task PassAsync(GameClient client, params GameClient[] everyone)
    {
        Assert.True(await client.SubmitActionAsync(new PassAction()));
        await _game.UntilAsync(() => !client.IsActionPending, everyone);
        await _game.SettleAsync(everyone);
    }

    [Fact]
    public void Settings_LimitWhatClientsSend_ByDefault()
    {
        GameServerSettings settings = new GameServerSettings("build");

        Assert.Equal(64 * 1024, settings.Connection.MaxReceivedMessageSize);
        Assert.Equal(50, settings.Connection.MaxReceivedMessagesPerSecond);
        Assert.True(settings.EndsWhenHostLeaves);
    }

    [Fact]
    public async Task HostLeavingTheLobby_TheNextPlayerLeadsAndCanStart()
    {
        GameClient ana = await _game.JoinAsync("Ana");
        GameClient bo = await _game.JoinAsync("Bo");
        GameClient cy = await _game.JoinAsync("Cy");

        await ana.DisposeAsync();
        await _game.UntilAsync(() => bo.Lobby.Players.Count == 2 && bo.Lobby.Players.Single(x => x.Name == "Bo").IsHost, bo, cy);
        await cy.SetReadyAsync(true);
        await _game.UntilAsync(() => _game.Server.Lobby.Players.Single(x => x.Name == "Cy").Ready);
        await bo.StartGameAsync();

        await _game.UntilAsync(() => bo.World is not null && cy.World is not null, bo, cy);
        Assert.Equal(new[] { "Bo", "Cy" }, bo.World.Players.Select(x => x.Name));
    }

    [Fact]
    public async Task HostLeavingAGame_TheGameGoesOn_AndItsTurnsArePassed()
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");
        GameClient bo = clients[1];

        await clients[0].DisposeAsync();
        await _game.UntilAsync(() => bo.Lobby.Players.Single(x => x.Name == "Bo").IsHost && bo.IsMyTurn, bo);
        await PassAsync(bo, bo);
        await _game.UntilAsync(() => bo.IsMyTurn, bo);

        Assert.True(bo.Lobby.InGame);
        Assert.False(bo.Lobby.Players.Single(x => x.Name == "Ana").IsHost);
    }

    [Fact]
    public async Task EveryoneLeavingAGame_TheGameWaits_UntilSomeoneComesBack()
    {
        List<GameClient> clients = await _game.StartGameAsync("Ana", "Bo");
        await clients[1].DisposeAsync();
        await _game.UntilAsync(() => _game.Server.Lobby.Players.Single(x => x.Name == "Bo").Connected == false);
        int version = _game.Server.Version;

        await clients[0].DisposeAsync();
        await Task.Delay(300);
        await _game.Server.CaptureWorldAsync();
        Assert.Equal(version, _game.Server.Version);

        GameClient bo = await _game.JoinAsync("Bo");
        await _game.UntilAsync(() => bo.World is not null && bo.IsMyTurn, bo);
        Assert.True(_game.Server.Lobby.Players.Single(x => x.Name == "Bo").IsHost);
        Assert.True(_game.Server.Version > version);
    }

    [Fact]
    public async Task AfterTheGame_TheLobbyLeaderIsSomeoneConnected()
    {
        await using GameTestHost game = new GameTestHost(names => TestGames.CreateWorld(names, world =>
        {
            foreach (PlayerCharacter player in world.Players)
            {
                player.AlterResourceCurrentValue(CharacterResource.Food, -100, new EventBag());
                player.AlterResourceCurrentValue(CharacterResource.Hp, -99, new EventBag());
            }
        }), dedicated: true);
        List<GameClient> clients = await game.StartGameAsync("Ana", "Bo");
        GameClient bo = clients[1];

        await clients[0].DisposeAsync();
        await game.UntilAsync(() => bo.IsMyTurn, bo);
        Assert.True(await bo.SubmitActionAsync(new PassAction()));
        await game.UntilAsync(() => bo.Lobby.InGame == false, bo);

        LobbyPlayer leader = Assert.Single(bo.Lobby.Players);
        Assert.Equal("Bo", leader.Name);
        Assert.True(leader.IsHost);
    }

    [Fact]
    public async Task ADeadPlayerComingBackToAnEmptyGame_TheGameKeepsWaitingForTheLiving()
    {
        await using GameTestHost game = new GameTestHost(names => TestGames.CreateWorld(names, world =>
        {
            world.Players[0].Die(world, new EventBag());
            world.AdvanceTurn();
        }), dedicated: true);
        List<GameClient> clients = await game.StartGameAsync("Ana", "Bo");
        int round = clients[0].World.CurrentRound;
        await clients[0].DisposeAsync();
        await clients[1].DisposeAsync();
        await game.UntilAsync(() => game.Server.Lobby.Players.All(x => !x.Connected));

        GameClient ana = await game.JoinAsync("Ana");
        await game.UntilAsync(() => ana.World is not null, ana);
        await game.SettleAsync(ana);

        Assert.Equal(round, ana.World.CurrentRound);
        Assert.True(ana.Lobby.InGame);
    }
}
