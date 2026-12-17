using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Saves;
using ConsoleRoguelike.Multiplayer.Server;
using ConsoleRoguelike.Networking.Client;
using ConsoleRoguelike.Networking.Discovery;
using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Shared.Logging;
using System.Net;
using System.Net.Sockets;

namespace ConsoleRoguelike.Application.Tests.Sessions;

/// <summary>
/// The three ways of playing through a server, with real servers and clients: in memory for single player, over TCP on this computer
/// for hosting and joining.
/// </summary>
public class OnlineGameTests : IAsyncLifetime
{
    private readonly List<OnlineGame> _games = new List<OnlineGame>();

    public Task InitializeAsync()
    {
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        foreach (OnlineGame game in _games)
        {
            await game.DisposeAsync();
        }
    }

    private OnlineGame Track(OnlineGame game)
    {
        _games.Add(game);
        return game;
    }

    private OnlineGame Host(BanList bans = null)
    {
        return Track(OnlineGame.CreateHost(0, bans ?? new BanList(), new NullLogger(), startingTimeMode: TimeMode.TurnBased));
    }

    private async Task<(OnlineGame Host, OnlineGame Guest)> HostWithGuestAsync()
    {
        OnlineGame host = Host();
        Assert.True((await host.JoinAsync("Ana")).Joined);
        OnlineGame guest = Track(OnlineGame.CreateGuest("127.0.0.1", host.Port, new NullLogger()));
        Task<JoinResult> joining = guest.JoinAsync("Bo");
        Polling.Until(() => host.JoinRequests.Pending.Count == 1, description: "the join request");
        host.JoinRequests.Accept(host.JoinRequests.Pending[0]);
        Assert.True((await joining).Joined);
        return (host, guest);
    }

    [Fact]
    public async Task SinglePlayer_CreatingACharacter_StartsTheGame()
    {
        OnlineGame game = Track(OnlineGame.CreateSinglePlayer(new NullLogger(), startingTimeMode: TimeMode.TurnBased));

        JoinResult result = await game.JoinAsync(OnlineGame.SinglePlayerName);
        await StartOnlineGame.PlayAsync(game);

        Assert.True(result.Joined);
        Assert.Equal(PlayerRole.SinglePlayer, game.Role);
        Assert.True(game.IsSinglePlayer);
        Assert.False(game.IsHost);
        Assert.Null(game.JoinRequests);
        Assert.Equal(OnlineGame.SinglePlayerName, Assert.Single(game.Client.World.Players).Name);
    }

    [Fact]
    public async Task GetSession_IsTheSameUntilEnded()
    {
        OnlineGame game = Track(OnlineGame.CreateSinglePlayer(new NullLogger(), startingTimeMode: TimeMode.TurnBased));
        await game.JoinAsync(OnlineGame.SinglePlayerName);
        await StartOnlineGame.PlayAsync(game);

        NetworkGameSession session = game.GetSession();
        Assert.Same(session, game.GetSession());
        Assert.Same(game.Client.World, session.World);

        game.EndSession();

        Assert.Null(game.Session);
        Assert.NotSame(session, game.GetSession());
    }

    [Fact]
    public async Task Host_ListensOnAFreePort_AndJoinsWithoutBeingAsked()
    {
        OnlineGame host = Host();

        JoinResult result = await host.JoinAsync("Ana");
        Polling.Until(() => host.Client.Lobby is not null, () => host.Client.Update(new EventBag()), "the lobby");

        Assert.True(result.Joined);
        Assert.True(host.Port > 0);
        Assert.Equal(PlayerRole.Host, host.Role);
        Assert.Empty(host.JoinRequests.Pending);
        Assert.True(Assert.Single(host.Client.Lobby.Players).IsHost);
    }

    [Fact]
    public void Host_PortInUse_Throws()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 0);
        listener.Start();
        try
        {
            int port = ((IPEndPoint)listener.LocalEndpoint).Port;

            Assert.ThrowsAny<SocketException>(() => OnlineGame.CreateHost(port, new BanList(), new NullLogger()));
        }
        finally
        {
            listener.Stop();
        }
    }

    [Fact]
    public async Task Guest_WaitsForTheHost_AndJoinsWhenAccepted()
    {
        OnlineGame host = Host();
        await host.JoinAsync("Ana");
        OnlineGame guest = Track(OnlineGame.CreateGuest("127.0.0.1", host.Port, new NullLogger()));

        Task<JoinResult> joining = guest.JoinAsync("Bo");
        Polling.Until(() => host.JoinRequests.Pending.Count == 1 && guest.Client.IsAwaitingApproval, description: "the join request");
        PendingJoinRequest request = host.JoinRequests.Pending[0];
        host.JoinRequests.Accept(request);

        Assert.True((await joining).Joined);
        Assert.Equal("Bo", request.Request.PlayerName);
        Assert.Equal(PlayerRole.Guest, guest.Role);
        Assert.False(guest.Client.IsAwaitingApproval);
    }

    [Fact]
    public async Task Guest_RejectedByTheHost_IsDeclined()
    {
        OnlineGame host = Host();
        await host.JoinAsync("Ana");
        OnlineGame guest = Track(OnlineGame.CreateGuest("127.0.0.1", host.Port, new NullLogger()));

        Task<JoinResult> joining = guest.JoinAsync("Bo");
        Polling.Until(() => host.JoinRequests.Pending.Count == 1, description: "the join request");
        host.JoinRequests.Reject(host.JoinRequests.Pending[0]);

        JoinResult result = await joining;
        Assert.False(result.Joined);
        Assert.Equal(RejectionReason.Declined, result.RejectionReason);
    }

    [Fact]
    public async Task Guest_BannedByTheHost_IsRejectedFromThenOnWithoutAsking()
    {
        BanList bans = new BanList();
        OnlineGame host = Host(bans);
        await host.JoinAsync("Ana");
        OnlineGame guest = Track(OnlineGame.CreateGuest("127.0.0.1", host.Port, new NullLogger()));
        Task<JoinResult> joining = guest.JoinAsync("Bo");
        Polling.Until(() => host.JoinRequests.Pending.Count == 1, description: "the join request");

        host.JoinRequests.Ban(host.JoinRequests.Pending[0]);

        Assert.Equal(RejectionReason.Banned, (await joining).RejectionReason);
        Assert.Contains("127.0.0.1", bans.Addresses);
        OnlineGame again = Track(OnlineGame.CreateGuest("127.0.0.1", host.Port, new NullLogger()));
        Assert.Equal(RejectionReason.Banned, (await again.JoinAsync("Bo")).RejectionReason);
        Assert.Empty(host.JoinRequests.Pending);
    }

    [Fact]
    public async Task Guest_WithNobodyListening_CantConnect()
    {
        TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        OnlineGame guest = Track(OnlineGame.CreateGuest("127.0.0.1", port, new NullLogger()));

        JoinResult result = await guest.JoinAsync("Bo");

        Assert.False(result.Joined);
        Assert.Null(result.RejectionReason);
        Assert.NotNull(result.Closure);
    }

    [Fact]
    public async Task HostLeaving_DisconnectsTheGuest_TellingWhy()
    {
        (OnlineGame host, OnlineGame guest) = await HostWithGuestAsync();

        await host.LeaveAsync();
        Polling.Until(() => guest.Client.Disconnection is not null, () => guest.Client.Update(new EventBag()), "the disconnection");

        Assert.Contains("The host left", guest.Client.Disconnection.Detail);
    }

    [Fact]
    public async Task GuestLeaving_LeavesTheLobby()
    {
        (OnlineGame host, OnlineGame guest) = await HostWithGuestAsync();
        Polling.Until(() => host.Client.Lobby?.Players.Count == 2, () => host.Client.Update(new EventBag()), "the guest in the lobby");

        await guest.LeaveAsync();

        Polling.Until(() => host.Client.Lobby.Players.Count == 1, () => host.Client.Update(new EventBag()), "the guest leaving");
    }

    [Fact]
    public async Task DisposeAsync_Twice_DoesNothingTheSecondTime()
    {
        OnlineGame game = OnlineGame.CreateSinglePlayer(new NullLogger(), startingTimeMode: TimeMode.TurnBased);
        await game.JoinAsync(OnlineGame.SinglePlayerName);

        await game.DisposeAsync();
        await game.DisposeAsync();

        Assert.False(game.Client.IsConnected);
    }

    private static SaveGameFolder Folder(string directory)
    {
        return OnlineGame.CreateSaveFolder(directory);
    }

    [Fact]
    public async Task SinglePlayer_SavedAndLoaded_PlaysTheSameWorld()
    {
        string directory = Path.Combine(Path.GetTempPath(), "ConsoleRoguelikeSaves-" + Guid.NewGuid().ToString("N"));
        try
        {
            OnlineGame game = Track(OnlineGame.CreateSinglePlayer(new NullLogger(), startingTimeMode: TimeMode.TurnBased));
            await game.JoinAsync(OnlineGame.SinglePlayerName);
            await StartOnlineGame.PlayAsync(game);
            Point position = game.Client.World.CurrentMap.GetInhabitantPosition(game.Client.Hero);
            Guid heroId = game.Client.Hero.Id;

            SaveGameInfo saved = await game.SaveAsync("Camp", Folder(directory));
            SaveGame save = Folder(directory).Load(Assert.Single(Folder(directory).List()));
            OnlineGame loaded = Track(OnlineGame.CreateFromSave(save, 0, new BanList(), new NullLogger()));
            Assert.True((await loaded.JoinAsync(save.Info.HostName)).Joined);
            await StartOnlineGame.PlayAsync(loaded);

            Assert.True(saved.SinglePlayer);
            Assert.Equal(OnlineGame.SinglePlayerName, saved.HostName);
            Assert.Equal(new[] { OnlineGame.SinglePlayerName }, saved.Players);
            Assert.Equal(PlayerRole.SinglePlayer, loaded.Role);
            Assert.Equal(saved.Name, loaded.LoadedSave.Name);
            Assert.Equal(heroId, loaded.Client.Hero.Id);
            Assert.Equal(position, loaded.Client.World.CurrentMap.GetInhabitantPosition(loaded.Client.Hero));
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
    }

    [Fact]
    public async Task HostedSave_IsLoadedAsAHostedGame()
    {
        string directory = Path.Combine(Path.GetTempPath(), "ConsoleRoguelikeSaves-" + Guid.NewGuid().ToString("N"));
        try
        {
            OnlineGame host = Host();
            await host.JoinAsync("Ana");
            await StartOnlineGame.PlayAsync(host);
            SaveGameInfo saved = await host.SaveAsync("Party", Folder(directory));

            OnlineGame loaded = Track(OnlineGame.CreateFromSave(Folder(directory).Load(saved), 0, new BanList(), new NullLogger()));

            Assert.False(saved.SinglePlayer);
            Assert.Equal("Ana", saved.HostName);
            Assert.Equal(PlayerRole.Host, loaded.Role);
            Assert.True((await loaded.JoinAsync(saved.HostName)).Joined);
            OnlineGame stranger = Track(OnlineGame.CreateGuest("127.0.0.1", loaded.Port, new NullLogger()));
            Assert.Equal(RejectionReason.GameFull, (await stranger.JoinAsync("Dan")).RejectionReason);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
    }

    [Fact]
    public async Task Save_WithoutAGameOrAsAGuest_IsRefused()
    {
        string directory = Path.Combine(Path.GetTempPath(), "ConsoleRoguelikeSaves-" + Guid.NewGuid().ToString("N"));
        (OnlineGame host, OnlineGame guest) = await HostWithGuestAsync();

        SaveGameException inLobby = await Assert.ThrowsAsync<SaveGameException>(() => host.SaveAsync("Camp", Folder(directory)));
        SaveGameException asGuest = await Assert.ThrowsAsync<SaveGameException>(() => guest.SaveAsync("Camp", Folder(directory)));

        Assert.Equal(SaveGameError.NoGame, inLobby.Error);
        Assert.Equal(SaveGameError.NotTheHost, asGuest.Error);
        Assert.False(Directory.Exists(directory));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Host_AnnouncesItsGameOnTheLocalNetwork(bool allowDifferentVersions)
    {
        DiscoverySettings discovery = new DiscoverySettings { Port = 0, SearchInterval = TimeSpan.FromMilliseconds(50) };
        OnlineGame host = Track(OnlineGame.CreateHost(0, new BanList(), new NullLogger(), discovery: discovery, allowDifferentVersions: allowDifferentVersions));
        await host.JoinAsync("Ana");
        await using LanGameFinder finder = new LanGameFinder(discovery, new List<System.Net.IPEndPoint> { new System.Net.IPEndPoint(System.Net.IPAddress.Loopback, host.Discovery.Port) });

        finder.Start();
        Polling.Until(() => finder.Games.Any(x => x.Announcement.Players == 1), () => host.Client.Update(new EventBag()), "the announcement");

        GameAnnouncement announcement = finder.Games.Single().Announcement;
        Assert.Equal("Ana", announcement.Name);
        Assert.True(announcement.IsPlayerName);
        Assert.Equal(host.Port, announcement.TcpPort);
        Assert.True(announcement.InLobby);
        Assert.Equal(allowDifferentVersions, announcement.AllowDifferentVersions);
        Assert.True(OnlineGame.IsCompatible(announcement));

        host.Server.AllowDifferentVersions = !allowDifferentVersions;
        Polling.Until(() => finder.Games.Any(x => x.Announcement.AllowDifferentVersions == !allowDifferentVersions),
                      () => host.Client.Update(new EventBag()), "the updated version setting in the announcement");
    }

    [Fact]
    public async Task Host_WhenTheDiscoveryPortIsTaken_IsStillHosted()
    {
        using System.Net.Sockets.Socket exclusive = new System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Dgram, System.Net.Sockets.ProtocolType.Udp) { ExclusiveAddressUse = true };
        exclusive.Bind(new System.Net.IPEndPoint(System.Net.IPAddress.Any, 0));
        int port = ((System.Net.IPEndPoint)exclusive.LocalEndPoint).Port;

        OnlineGame host = Track(OnlineGame.CreateHost(0, new BanList(), new NullLogger(), null, new DiscoverySettings { Port = port }));

        Assert.Null(host.Discovery);
        Assert.True((await host.JoinAsync("Ana")).Joined);
    }

    [Fact]
    public void IsCompatible_NeedsTheSameProtocolAndBuild()
    {
        GameAnnouncement same = new GameAnnouncement(Guid.NewGuid(), "Ana's game", GameProtocol.Version, OnlineGame.BuildFingerprint, 1, 8, 47700, true);

        Assert.True(OnlineGame.IsCompatible(same));
        Assert.False(OnlineGame.IsCompatible(same with { BuildFingerprint = "other" }));
        Assert.False(OnlineGame.IsCompatible(same with { ProtocolVersion = GameProtocol.Version + 1 }));
    }

    [Fact]
    public async Task NewGame_StartsInContinuousTime()
    {
        OnlineGame game = Track(OnlineGame.CreateSinglePlayer(new NullLogger()));
        await game.JoinAsync(OnlineGame.SinglePlayerName);

        await StartOnlineGame.PlayAsync(game);

        Assert.Equal(TimeMode.Continuous, game.Client.World.TimeMode);
    }
}
