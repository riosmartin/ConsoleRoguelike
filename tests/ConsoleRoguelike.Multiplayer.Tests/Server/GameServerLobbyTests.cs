using ConsoleRoguelike.Multiplayer.Client;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Networking.Client;
using ConsoleRoguelike.Networking.Messages;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

/// <summary>
/// The lobby of a <see cref="Multiplayer.Server.GameServer"/>: who joins, who is the host, and starting the game.
/// </summary>
public class GameServerLobbyTests : IAsyncDisposable
{
    private readonly RecordingApprover _host = new RecordingApprover();
    private readonly GameTestHost _game;

    public GameServerLobbyTests()
    {
        _game = new GameTestHost(hostApprover: _host, maxPlayers: 3);
    }

    public ValueTask DisposeAsync()
    {
        return _game.DisposeAsync();
    }

    [Fact]
    public async Task FirstPlayer_IsTheHostAndJoinsWithoutAsking()
    {
        GameClient ana = await _game.JoinAsync("Ana");

        LobbyPlayer host = Assert.Single(ana.Lobby.Players);
        Assert.True(host.IsHost);
        Assert.Equal("Ana", host.Name);
        Assert.Equal(ana.PlayerId, host.PlayerId);
        Assert.False(ana.Lobby.InGame);
        Assert.Empty(_host.Requests);
    }

    [Fact]
    public async Task NextPlayers_AreApprovedByTheHostAndEveryoneSeesTheLobby()
    {
        GameClient ana = await _game.JoinAsync("Ana");

        GameClient bo = await _game.JoinAsync("Bo");
        await _game.UntilAsync(() => ana.Lobby.Players.Count == 2, ana);

        Assert.Equal("Bo", Assert.Single(_host.Requests).PlayerName);
        Assert.Equal(new[] { "Ana", "Bo" }, ana.Lobby.Players.Select(x => x.Name));
        Assert.Equal(new[] { true, false }, bo.Lobby.Players.Select(x => x.IsHost));
        Assert.NotEqual(ana.PlayerId, bo.PlayerId);
    }

    [Fact]
    public async Task HostRejecting_KeepsThePlayerOut()
    {
        await _game.JoinAsync("Ana");
        _host.Accepts = false;

        JoinResult result = await _game.TryJoinAsync(_game.CreateClient(), "Bo");

        Assert.Equal(RejectionReason.Declined, result.RejectionReason);
        Assert.Single(_game.Server.Lobby.Players);
    }

    [Fact]
    public async Task NamesInUseAndAFullLobby_AreRejected()
    {
        await _game.JoinAsync("Ana");
        await _game.JoinAsync("Bo");
        await _game.JoinAsync("Cid");

        Assert.Equal(RejectionReason.NameInUse, (await _game.TryJoinAsync(_game.CreateClient(), " ana ")).RejectionReason);
        Assert.Equal(RejectionReason.GameFull, (await _game.TryJoinAsync(_game.CreateClient(), "Dee")).RejectionReason);
    }

    [Fact]
    public async Task StartGame_OnlyTheHostOnceEveryoneElseIsReady()
    {
        GameClient ana = await _game.JoinAsync("Ana");
        GameClient bo = await _game.JoinAsync("Bo");

        await bo.StartGameAsync();
        await ana.StartGameAsync();
        await Task.Delay(200);
        _game.Update(ana, bo);
        Assert.Null(ana.World);

        await bo.SetReadyAsync(true);
        await _game.UntilAsync(() => ana.Lobby.Players.Single(x => x.Name == "Bo").Ready, ana);
        await ana.StartGameAsync();
        await _game.UntilAsync(() => ana.World is not null && bo.World is not null, ana, bo);

        Assert.True(ana.Lobby.InGame);
    }

    [Fact]
    public async Task LeavingTheLobby_RemovesThePlayer()
    {
        GameClient ana = await _game.JoinAsync("Ana");
        GameClient bo = await _game.JoinAsync("Bo");

        await bo.LeaveAsync("Bye");

        await _game.UntilAsync(() => ana.Lobby.Players.Count == 1, ana);
    }

    [Fact]
    public async Task HostLeaving_StopsTheServerForEveryone()
    {
        GameClient ana = await _game.JoinAsync("Ana");
        GameClient bo = await _game.JoinAsync("Bo");

        await ana.LeaveAsync("Closing the game");

        await _game.UntilAsync(() => bo.Disconnection is not null, bo);
        Assert.Equal("The host left", bo.Disconnection.Detail);
    }

    [Fact]
    public async Task AfterTheGameStarted_NewNamesAreRejected()
    {
        await _game.StartGameAsync("Ana", "Bo");

        JoinResult result = await _game.TryJoinAsync(_game.CreateClient(), "Cid");

        Assert.Equal(RejectionReason.GameAlreadyStarted, result.RejectionReason);
    }
}
