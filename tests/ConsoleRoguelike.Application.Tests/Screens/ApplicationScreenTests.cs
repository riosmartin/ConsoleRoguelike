using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Menus;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Multiplayer.Saves;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Networking.Client;
using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Networking.Messages;
using ConsoleRoguelike.Networking.Transports;
using ConsoleRoguelike.Networking.Server;
using ConsoleRoguelike.Multiplayer.Server;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.Application.Screens.Main.States;
using SadConsole.UI;
using SadConsole.UI.Controls;
using ConsoleRoguelike.Multiplayer.Serialization;
using ConsoleRoguelike.Networking.Discovery;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Shared.Logging;
using SadConsole.Input;
using System.Net;
using System.Net.Sockets;

namespace ConsoleRoguelike.Application.Tests.Screens;

/// <summary>
/// The whole application, from the start menu to a game, with real servers: single player in memory, and a host and a guest
/// (two application screens) over TCP on this computer.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class ApplicationScreenTests : IAsyncLifetime
{
    private static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(16);
    private readonly List<ApplicationScreen> _applications = new List<ApplicationScreen>();
    private readonly List<GameServer> _dedicatedServers = new List<GameServer>();
    //Games are announced and searched for on a port of these tests' own, so games on the real network don't show up.
    private readonly DiscoverySettings _discovery = new DiscoverySettings { Port = FreeUdpPort(), SearchInterval = TimeSpan.FromMilliseconds(100) };
    private readonly string _savesDirectory = Path.Combine(Path.GetTempPath(), "ConsoleRoguelikeSaves-" + Guid.NewGuid().ToString("N"));

    public Task InitializeAsync()
    {
        HeadlessGameHost.Start();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        foreach (ApplicationScreen application in _applications)
        {
            await application.DisposeAsync();
        }
        foreach (GameServer server in _dedicatedServers)
        {
            await server.DisposeAsync();
        }
        if (Directory.Exists(_savesDirectory))
            Directory.Delete(_savesDirectory, true);
    }

    private ApplicationScreen Create()
    {
        ApplicationScreen application = new ApplicationScreen(new NullLogger(), _savesDirectory, _discovery, startingTimeMode: TimeMode.TurnBased);
        _applications.Add(application);
        return application;
    }

    private static void Press(ApplicationScreen application, Keys key)
    {
        application.ProcessKeyboard(KeyboardInput.Press(key));
    }

    private void Until(Func<bool> condition, string description)
    {
        Polling.Until(condition, () => _applications.ForEach(x => x.Update(Frame)), description);
    }

    private void FinishCreation(ApplicationScreen application, bool customize = false)
    {
        Until(() => application.CreationScreen is not null, "the character creator");
        if (customize)
        {
            Press(application, Keys.Right);
            Press(application, Keys.E);
            Press(application, Keys.Right);
            Press(application, Keys.E);
            Press(application, Keys.Down);
            Press(application, Keys.B);
            Press(application, Keys.E);
            TextBox name = application.CreationScreen.ContainedScreen.SadComponents.OfType<ControlHost>().Single().OfType<TextBox>().Single();
            name.Text = "Lantern";
        }
        else
        {
            for (int tab = 0; tab < 3; tab++)
                Press(application, Keys.E);
        }
        Press(application, Keys.Enter);
        Until(() => application.CreationScreen is null, "the character submission");
    }

    private static int FreeUdpPort()
    {
        using UdpClient udp = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        return ((IPEndPoint)udp.Client.LocalEndPoint).Port;
    }

    private static int FreePort()
    {
        TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private (ApplicationScreen Host, int Port) Host(string name = "Ana")
    {
        ApplicationScreen host = Create();
        int port = FreePort();
        Press(host, Keys.H);
        host.HostScreen.NameField.Text = name;
        host.HostScreen.PortField.Text = port.ToString();
        Press(host, Keys.Enter);
        FinishCreation(host);
        Until(() => host.CurrentScreen == host.LobbyScreen, "the host's lobby");
        return (host, port);
    }

    private ApplicationScreen Join(int port, string name = "Bo")
    {
        ApplicationScreen guest = Create();
        Press(guest, Keys.J);
        guest.JoinScreen.NameField.Text = name;
        guest.JoinScreen.PortField.Text = port.ToString();
        Press(guest, Keys.Enter);
        return guest;
    }

    private (ApplicationScreen Host, ApplicationScreen Guest) HostWithGuestInTheLobby()
    {
        (ApplicationScreen host, int port) = Host();
        ApplicationScreen guest = Join(port);
        Until(() => host.Game.JoinRequests.Pending.Count == 1, "the join request");
        Press(host, Keys.F1);
        FinishCreation(guest);
        Until(() => guest.CurrentScreen == guest.LobbyScreen && host.Game.Client.Lobby?.Players.Count == 2, "the guest in the lobby");
        return (host, guest);
    }

    [Fact]
    public void Constructor_ShowsTheStartMenu()
    {
        ApplicationScreen application = Create();

        Assert.Same(application.StartMenuScreen, application.CurrentScreen);
        Assert.True(application.StartMenuScreen.IsVisible);
        Assert.False(application.HostScreen.IsVisible);
        Assert.Null(application.Game);
        Assert.Contains("[N] New game", ScreenText.All(application.StartMenuScreen));
    }

    [Fact]
    public void Escape_OnTheStartMenu_AsksToExit()
    {
        ApplicationScreen application = Create();
        int exits = 0;
        application.OnExitSignal += () => exits++;

        Press(application, Keys.Escape);

        Assert.Equal(1, exits);
    }

    [Fact]
    public void HostAndJoinScreens_GoBackWithEscape()
    {
        ApplicationScreen application = Create();

        Press(application, Keys.H);
        Assert.Same(application.HostScreen, application.CurrentScreen);
        Press(application, Keys.Escape);
        Assert.Same(application.StartMenuScreen, application.CurrentScreen);

        Press(application, Keys.J);
        Assert.Same(application.JoinScreen, application.CurrentScreen);
        Assert.Equal(JoinScreen.DefaultAddress, application.JoinScreen.AddressField.Text);
        Assert.Equal(OnlineGame.DefaultPort.ToString(), application.JoinScreen.PortField.Text);
        Press(application, Keys.Escape);
        Assert.Same(application.StartMenuScreen, application.CurrentScreen);
    }

    [Fact]
    public async Task Host_F4InTheLobby_ChangesWhetherGuestsWithDifferentVersionsCanJoin()
    {
        ApplicationScreen host = Create();
        int port = FreePort();
        Press(host, Keys.H);
        Assert.Contains("Allow different versions (off)", ScreenText.All(host.HostScreen));
        Press(host, Keys.F4);
        Assert.Contains("Allow different versions (on)", ScreenText.All(host.HostScreen));
        Press(host, Keys.Escape);
        Press(host, Keys.H);
        Assert.Contains("Allow different versions (off)", ScreenText.All(host.HostScreen));

        Press(host, Keys.F4);
        host.HostScreen.NameField.Text = "Ana";
        host.HostScreen.PortField.Text = port.ToString();
        Press(host, Keys.Enter);
        FinishCreation(host);
        Until(() => host.CurrentScreen == host.LobbyScreen, "the host's lobby");

        Assert.Contains("Allow different versions (on)", ScreenText.All(host.LobbyScreen));
        Press(host, Keys.F4);
        Assert.Contains("Allow different versions (off)", ScreenText.All(host.LobbyScreen));
        Hello hello = new Hello(GameProtocol.Version + 1, "another-build", "Bo");
        await using NetworkClient rejectedGuest = CreateNetworkGuest(port);
        JoinResult rejected = await rejectedGuest.JoinAsync(hello).WaitAsync(TimeSpan.FromSeconds(10));
        Assert.Equal(RejectionReason.DifferentProtocol, rejected.RejectionReason);

        Press(host, Keys.F4);
        Assert.Contains("Allow different versions (on)", ScreenText.All(host.LobbyScreen));
        await using NetworkClient guest = CreateNetworkGuest(port);
        Task<JoinResult> join = guest.JoinAsync(hello);
        Until(() => host.Game.JoinRequests.Pending.Count == 1, "the guest's join request");
        Assert.False(join.IsCompleted);
        Press(host, Keys.F1);

        Assert.True((await join.WaitAsync(TimeSpan.FromSeconds(10))).Joined);
    }

    private static NetworkClient CreateNetworkGuest(int port)
    {
        return new NetworkClient(new TcpTransport(JoinScreen.DefaultAddress, port), new JsonMessageSerializer(GameProtocol.CreateMessageTypes()),
                                 new ConnectionSettings());
    }

    [Fact]
    public void NewGame_StartsASinglePlayerGame()
    {
        ApplicationScreen application = Create();

        Press(application, Keys.N);
        Assert.Same(application.WaitingScreen, application.CurrentScreen);
        FinishCreation(application);
        Until(() => application.CurrentScreen == application.RootScreen, "the game");

        Assert.Equal(PlayerRole.SinglePlayer, application.RootScreen.Role);
        Assert.IsType<NetworkGameSession>(application.RootScreen.Session);
        Assert.Equal(OnlineGame.SinglePlayerName, application.RootScreen.Session.Hero.Name);
        Assert.Null(application.RootScreen.JoinRequestsScreen);
        Assert.Same(application.RootScreen.MainScreen, application.RootScreen.ActiveScreen);
    }

    [Fact]
    public void NewGame_CancellingWhileTheWorldIsCreated_GoesBackToTheStartMenu()
    {
        ApplicationScreen application = Create();
        Press(application, Keys.N);

        Press(application, Keys.Escape);

        Assert.Same(application.StartMenuScreen, application.CurrentScreen);
        Assert.Null(application.Game);
    }

    [Fact]
    public void LeavingASinglePlayerGame_AsksFirst_ThenGoesBackToTheStartMenu()
    {
        ApplicationScreen application = PlayAlone();
        RootScreen root = application.RootScreen;

        root.OpenPauseMenu();
        root.ProcessKeyboard(KeyboardInput.Press(Keys.L));
        Assert.True(root.PauseMenuScreen.IsConfirming);
        root.ProcessKeyboard(KeyboardInput.Press(Keys.Y));
        application.Update(Frame);

        Assert.Same(application.StartMenuScreen, application.CurrentScreen);
        Assert.Null(application.Game);
        Assert.Null(application.RootScreen);
        Assert.Equal(string.Empty, application.StartMenuScreen.Status);
    }

    [Theory]
    [InlineData("", "47700", "Write your name")]
    [InlineData("Ana", "port", "The port must be a number from 1 to 65535")]
    [InlineData("Ana", "70000", "The port must be a number from 1 to 65535")]
    public void Host_WithWrongInput_SaysWhatIsWrong(string name, string port, string expected)
    {
        ApplicationScreen application = Create();
        Press(application, Keys.H);
        application.HostScreen.NameField.Text = name;
        application.HostScreen.PortField.Text = port;

        Press(application, Keys.Enter);

        Assert.Same(application.HostScreen, application.CurrentScreen);
        Assert.Equal(expected, application.HostScreen.Status);
        Assert.Null(application.Game);
    }

    [Fact]
    public void Host_PortInUse_SaysSo()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 0);
        listener.Start();
        try
        {
            ApplicationScreen application = Create();
            Press(application, Keys.H);
            application.HostScreen.NameField.Text = "Ana";
            application.HostScreen.PortField.Text = ((IPEndPoint)listener.LocalEndpoint).Port.ToString();

            Press(application, Keys.Enter);

            Assert.StartsWith("The game can't be hosted on port", application.HostScreen.Status);
            Assert.Null(application.Game);
        }
        finally
        {
            listener.Stop();
        }
    }

    [Fact]
    public void Host_ShowsTheLobby_WithTheHostAndHowToJoin()
    {
        (ApplicationScreen host, int port) = Host();

        Until(() => host.Game.Client.Lobby is not null, "the lobby state");
        string text = ScreenText.All(host.LobbyScreen);

        Assert.Contains("Ana", text);
        Assert.Contains("Host", text);
        Assert.Contains($"port {port}", text);
        Assert.Contains("Nobody is asking to join", text);
        Assert.Contains("Nobody is banned", text);
        Assert.Contains("[Enter] Start the game", text);
    }

    [Fact]
    public void LeavingTheLobby_GoesBackToTheStartMenu()
    {
        (ApplicationScreen host, int _) = Host();

        Press(host, Keys.Escape);

        Assert.Same(host.StartMenuScreen, host.CurrentScreen);
        Assert.Null(host.Game);
        Assert.Null(host.LobbyScreen);
    }

    [Fact]
    public void Join_WithNobodyListening_SaysItCouldNotConnect()
    {
        ApplicationScreen guest = Join(FreePort());

        Until(() => guest.JoinScreen.Status.StartsWith("Couldn't connect"), "the failure");

        Assert.Same(guest.JoinScreen, guest.CurrentScreen);
        Assert.Null(guest.Game);
    }

    [Fact]
    public void Join_RejectedByTheHost_SaysSo()
    {
        (ApplicationScreen host, int port) = Host();
        ApplicationScreen guest = Join(port);
        Until(() => guest.JoinScreen.Status == "Waiting for the host to let you in...", "the guest waiting");

        Press(host, Keys.F2);
        Until(() => guest.JoinScreen.Status == "The host didn't let you in", "the rejection");

        Assert.Null(guest.Game);
    }

    [Fact]
    public void Join_CancelledWhileWaitingForTheHost_GoesBack()
    {
        (ApplicationScreen host, int port) = Host();
        ApplicationScreen guest = Join(port);
        Until(() => host.Game.JoinRequests.Pending.Count == 1, "the join request");

        Press(guest, Keys.Escape);

        Assert.Same(guest.StartMenuScreen, guest.CurrentScreen);
        Assert.Null(guest.Game);
        Until(() => host.Game.JoinRequests.Pending.Count == 0, "the request going away");
    }

    [Fact]
    public void Ban_InTheLobby_IsListedAndCanBeRemoved()
    {
        (ApplicationScreen host, int port) = Host();
        Join(port);
        Until(() => host.Game.JoinRequests.Pending.Count == 1, "the join request");

        Press(host, Keys.F3);
        host.Update(Frame);
        Assert.Contains("127.0.0.1", ScreenText.All(host.LobbyScreen));
        Assert.Equal("127.0.0.1", host.LobbyScreen.SelectedBan);

        Press(host, Keys.Delete);

        Assert.Empty(host.Game.JoinRequests.Bans.Addresses);
        Assert.Contains("Nobody is banned", ScreenText.All(host.LobbyScreen));

        for (int i = 1; i <= 30; i++)
            host.Game.JoinRequests.Bans.Ban($"192.168.1.{i}");
        host.LobbyScreen.Refresh();
        int x = host.LobbyScreen.Width - 2;
        int[] track = Enumerable.Range(1, host.LobbyScreen.Height - 2)
            .Where(y => host.LobbyScreen.Surface[x, y].Glyph is 176 or 219).ToArray();
        Assert.NotEmpty(track);
        Assert.Equal(219, host.LobbyScreen.Surface[x, track.First()].Glyph);
        Assert.Equal(176, host.LobbyScreen.Surface[x, track.Last()].Glyph);

        string firstBan = host.LobbyScreen.SelectedBan;
        MouseInput.Drag(host, host.LobbyScreen, new Point(x, track.First()), new Point(x, track.Last()));
        Assert.Equal(219, host.LobbyScreen.Surface[x, track.Last()].Glyph);
        Assert.Equal(firstBan, host.LobbyScreen.SelectedBan);
        host.LobbyScreen.Refresh();
        Assert.Equal(219, host.LobbyScreen.Surface[x, track.Last()].Glyph);

        for (int i = 0; i < 30; i++)
            Press(host, Keys.Down);
        Assert.Equal(176, host.LobbyScreen.Surface[x, track.First()].Glyph);
        Assert.Equal(219, host.LobbyScreen.Surface[x, track.Last()].Glyph);
    }

    [Fact]
    public void HostAndGuest_PlayTogether_UntilTheHostEndsTheGame()
    {
        (ApplicationScreen host, ApplicationScreen guest) = HostWithGuestInTheLobby();
        Assert.Contains("Waiting for everyone to be ready", host.LobbyScreen.Status);

        Press(guest, Keys.R);
        Until(() => host.LobbyScreen.Status == "Everyone is ready", "the guest ready");
        Assert.Contains("[R] Not ready", ScreenText.All(guest.LobbyScreen));
        Press(host, Keys.Enter);
        Until(() => host.CurrentScreen == host.RootScreen && guest.CurrentScreen == guest.RootScreen, "the game");

        Assert.Equal(PlayerRole.Host, host.RootScreen.Role);
        Assert.Equal(PlayerRole.Guest, guest.RootScreen.Role);
        Assert.NotNull(host.RootScreen.JoinRequestsScreen);
        Assert.Null(guest.RootScreen.JoinRequestsScreen);
        Assert.Equal(new[] { "Ana", "Bo" }, guest.RootScreen.World.Players.Select(x => x.Name));
        Assert.Equal("Bo", guest.RootScreen.Session.Hero.Name);

        host.RootScreen.OpenPauseMenu();
        host.RootScreen.ProcessKeyboard(KeyboardInput.Press(Keys.L));
        host.RootScreen.ProcessKeyboard(KeyboardInput.Press(Keys.Y));
        Until(() => guest.CurrentScreen == guest.StartMenuScreen, "the guest back in the start menu");

        Assert.Same(host.StartMenuScreen, host.CurrentScreen);
        Assert.Equal("The connection with the game was lost: The host left", guest.StartMenuScreen.Status);
    }

    [Fact]
    public void GuestLeaving_FromThePauseMenu_DoesNotAsk_AndTheHostSeesItAway()
    {
        (ApplicationScreen host, ApplicationScreen guest) = HostWithGuestInTheLobby();
        Press(guest, Keys.R);
        Until(() => host.LobbyScreen.Status == "Everyone is ready", "the guest ready");
        Press(host, Keys.Enter);
        Until(() => host.CurrentScreen == host.RootScreen && guest.CurrentScreen == guest.RootScreen, "the game");
        PlayerCharacter bo = host.RootScreen.World.Players[1];

        guest.RootScreen.OpenPauseMenu();
        guest.RootScreen.ProcessKeyboard(KeyboardInput.Press(Keys.L));
        guest.Update(Frame);
        Until(() => host.RootScreen.Session.IsAway(bo), "the guest away");

        Assert.Same(guest.StartMenuScreen, guest.CurrentScreen);
        Assert.Contains("Bo left the game", GameScreens.LogText(host.RootScreen));
    }

    private ApplicationScreen PlayAlone()
    {
        ApplicationScreen application = Create();
        Press(application, Keys.N);
        FinishCreation(application);
        Until(() => application.CurrentScreen == application.RootScreen, "the game");
        return application;
    }

    private void Save(ApplicationScreen application, string name)
    {
        RootScreen root = application.RootScreen;
        root.OpenPauseMenu();
        root.ProcessKeyboard(KeyboardInput.Press(Keys.S));
        root.SaveGameScreen.NameField.Text = name;
        root.ProcessKeyboard(KeyboardInput.Press(Keys.Enter));
        Until(() => root.SaveGameScreen.Status != "Saving...", "the save");
    }

    private static void Leave(ApplicationScreen application)
    {
        application.RootScreen.OpenPauseMenu();
        application.RootScreen.ProcessKeyboard(KeyboardInput.Press(Keys.L));
        application.RootScreen.ProcessKeyboard(KeyboardInput.Press(Keys.Y));
        application.Update(Frame);
    }

    [Fact]
    public void LoadGame_WithoutSaves_ShowsAnEmptyList_AndEscapeGoesBack()
    {
        ApplicationScreen application = Create();

        Press(application, Keys.L);
        Assert.Same(application.LoadGameScreen, application.CurrentScreen);
        Assert.Contains("There are no saved games", ScreenText.All(application.LoadGameScreen));

        Press(application, Keys.Escape);
        Assert.Same(application.StartMenuScreen, application.CurrentScreen);
    }

    [Fact]
    public void SinglePlayerGame_SavedAndLoaded_IsTheSameGame()
    {
        ApplicationScreen application = Create();
        Press(application, Keys.N);
        FinishCreation(application, customize: true);
        Until(() => application.RootScreen is not null, "the customized game");
        PlayerCharacter hero = application.RootScreen.Session.Hero;
        Point position = application.RootScreen.World.CurrentMap.GetInhabitantPosition(hero);
        Assert.Equal("Lantern", hero.Name);
        Assert.Equal(1, hero.GetAttribute(CharacterAttribute.Strength));
        Assert.Equal(1, hero.GetSkill(CharacterSkill.RedMagic));
        Assert.Equal(1, hero.GetResourceCurrentValue(CharacterResource.RedMana));
        Guid itemId = Assert.Single(hero.GetItems()).Id;
        Assert.True(hero.Gold < 500);

        Save(application, "Camp");
        Assert.Equal("Saved as 'Camp'", application.RootScreen.SaveGameScreen.Status);
        Assert.True(File.Exists(Path.Combine(_savesDirectory, "Camp.save")));
        Leave(application);

        Press(application, Keys.L);
        Assert.Equal(new[] { "Camp" }, application.LoadGameScreen.Saves.Select(x => x.Name));
        Press(application, Keys.Enter);
        Assert.Same(application.WaitingScreen, application.CurrentScreen);
        Assert.Equal("Loading 'Camp'...", application.WaitingScreen.Message);
        Until(() => application.CurrentScreen == application.RootScreen, "the loaded game");

        Assert.Equal(PlayerRole.SinglePlayer, application.RootScreen.Role);
        PlayerCharacter loaded = application.RootScreen.Session.Hero;
        Assert.Equal(hero.Id, loaded.Id);
        Assert.Equal("Lantern", loaded.Name);
        Assert.Equal(1, loaded.GetAttribute(CharacterAttribute.Strength));
        Assert.Equal(1, loaded.GetSkill(CharacterSkill.RedMagic));
        Assert.Equal(itemId, Assert.Single(loaded.GetItems()).Id);
        Assert.Equal(hero.Gold, loaded.Gold);
        Assert.Equal(position, application.RootScreen.World.CurrentMap.GetInhabitantPosition(loaded));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GameOver_ReturnsToStartMenuOrAFreshLobby(bool singlePlayer)
    {
        World world = new TestWorldBuilder().Build();
        PlayerCharacter hero = world.Players[0];
        hero.AlterResourceCurrentValue(CharacterResource.Food, -hero.GetResourceCurrentValue(CharacterResource.Food), new EventBag());
        hero.AlterResourceCurrentValue(CharacterResource.Hp, 1 - hero.GetResourceCurrentValue(CharacterResource.Hp), new EventBag());
        WorldState state = world.CaptureState() with { PlayerCharacters = new() { [OnlineGame.SinglePlayerName] = hero.Id } };
        OnlineGame.CreateSaveFolder(_savesDirectory).Save("Last Turn", singlePlayer, OnlineGame.SinglePlayerName, new() { hero.Name }, state);
        ApplicationScreen application = Create();
        Press(application, Keys.L);
        application.LoadGameScreen.PortField.Text = FreePort().ToString();
        Press(application, Keys.Enter);
        if (!singlePlayer)
        {
            Until(() => application.Game?.Client.Lobby?.Players.Any(x => x.CharacterId == hero.Id) == true, "the saved lobby");
            Press(application, Keys.Enter);
        }
        Until(() => application.RootScreen?.Session.IsMyTurn == true, "the hero's last turn");

        application.RootScreen.Session.SubmitAction(new PassAction());
        Until(() => application.RootScreen.ActiveScreen == application.RootScreen.GameOverScreen, "game over");
        Press(application, Keys.Enter);
        if (singlePlayer)
        {
            Until(() => application.CurrentScreen == application.StartMenuScreen, "the main menu");
            Assert.Null(application.Game);
        }
        else
        {
            Until(() => application.LobbyScreen is not null && application.CurrentScreen == application.LobbyScreen &&
                        application.Game.Client.Lobby?.CatalogSeed is not null, "a fresh lobby");
            Assert.All(application.Game.Client.Lobby.Players, player => Assert.Null(player.CharacterId));
            Press(application, Keys.C);
            FinishCreation(application);
            Press(application, Keys.Enter);
            Until(() => application.RootScreen?.Session.IsMyTurn == true, "a new game");
            Assert.NotEqual(hero.Id, application.RootScreen.Session.Hero.Id);
        }
    }

    [Fact]
    public void Save_WithANameAlreadyUsed_SaysSo()
    {
        ApplicationScreen application = PlayAlone();
        Save(application, "Camp");

        Save(application, "CAMP");

        Assert.Equal("There is already a save with that name", application.RootScreen.SaveGameScreen.Status);
        Assert.Single(Directory.GetFiles(_savesDirectory, "*.save"));
    }

    [Fact]
    public void HostedSave_LoadsIntoTheLobby_WithTheOriginalParty()
    {
        (ApplicationScreen host, int port) = Host();
        Press(host, Keys.Enter);
        Until(() => host.CurrentScreen == host.RootScreen, "the game");
        Save(host, "Party");
        Leave(host);

        Press(host, Keys.L);
        host.LoadGameScreen.PortField.Text = port.ToString();
        Press(host, Keys.Enter);
        Until(() => host.CurrentScreen == host.LobbyScreen, "the lobby");
        string lobby = ScreenText.All(host.LobbyScreen);
        Assert.Contains("Loaded game 'Party'. Choose from its original party:", lobby);
        Assert.Equal(PlayerRole.Host, host.Game.Role);

        ApplicationScreen guest = Join(port);
        Until(() => guest.JoinScreen.Status == "The game is full", "the original party's capacity");
    }

    [Fact]
    public void SaveFromAnotherBuild_IsLoaded()
    {
        ApplicationScreen application = PlayAlone();
        PlayerCharacter hero = application.RootScreen.Session.Hero;
        Save(application, "Camp");
        Leave(application);
        SaveGameFolder thisBuild = OnlineGame.CreateSaveFolder(_savesDirectory);
        SaveGameFolder otherBuild = new SaveGameFolder(_savesDirectory, new StateJsonSerializer(new GameTypeNames(typeof(Hero).Assembly)), "another-build");
        otherBuild.Save("Old", true, OnlineGame.SinglePlayerName, new List<string> { OnlineGame.SinglePlayerName }, thisBuild.Load(thisBuild.List()[0]).World, DateTime.UtcNow.AddDays(1));

        Press(application, Keys.L);
        Assert.Equal("Old", application.LoadGameScreen.SelectedSave.Name);
        Press(application, Keys.Enter);
        Until(() => application.CurrentScreen == application.RootScreen, "the loaded game");

        Assert.Equal(hero.Id, application.RootScreen.Session.Hero.Id);
    }

    [Fact]
    public void SaveThatCantBeRead_SaysSo()
    {
        ApplicationScreen application = Create();
        Directory.CreateDirectory(_savesDirectory);
        File.WriteAllText(Path.Combine(_savesDirectory, "Broken.save"), "not a save");
        SaveGameInfo broken = new SaveGameInfo("Broken", DateTime.UtcNow, true, OnlineGame.SinglePlayerName, new List<string> { OnlineGame.SinglePlayerName }, 1, "b") { FilePath = Path.Combine(_savesDirectory, "Broken.save") };
        Press(application, Keys.L);
        application.LoadGameScreen.SetSaves(new List<SaveGameInfo> { broken });

        Press(application, Keys.Enter);

        Assert.Same(application.LoadGameScreen, application.CurrentScreen);
        Assert.StartsWith("The save couldn't be read", application.LoadGameScreen.Status);
        Assert.Null(application.Game);
    }

    [Fact]
    public void MenuTextField_AfterBeingClicked_LeavesTheKeysToTheMenu()
    {
        ApplicationScreen application = Create();
        Press(application, Keys.H);

        MouseInput.Click(application.HostScreen.ContainedScreen, application.HostScreen.PortField.Position + new Point(1, 0));
        Assert.Same(application.HostScreen, GameHost.Instance.FocusedScreenObjects.ScreenObject);
        GameHost.Instance.FocusedScreenObjects.ScreenObject.ProcessKeyboard(KeyboardInput.Press(Keys.Escape));

        Assert.Same(application.StartMenuScreen, application.CurrentScreen);
    }

    [Fact]
    public void SaveThisBuildCantRestore_SaysSo()
    {
        ApplicationScreen application = PlayAlone();
        Save(application, "Camp");
        Leave(application);
        //As if the save came from a build with a character type this one no longer has.
        string path = Path.Combine(_savesDirectory, "Camp.save");
        string json;
        using (System.IO.Compression.GZipStream input = new System.IO.Compression.GZipStream(File.OpenRead(path), System.IO.Compression.CompressionMode.Decompress))
        using (StreamReader reader = new StreamReader(input))
            json = reader.ReadToEnd();
        Assert.Contains("\"ConsoleRoguelike.Demo.Characters.Hero\"", json);
        using (System.IO.Compression.GZipStream output = new System.IO.Compression.GZipStream(File.Create(path), System.IO.Compression.CompressionLevel.Optimal))
        using (StreamWriter writer = new StreamWriter(output))
            writer.Write(json.Replace("\"ConsoleRoguelike.Demo.Characters.Hero\"", "\"ConsoleRoguelike.Demo.Characters.RemovedHero\""));

        Press(application, Keys.L);
        Press(application, Keys.Enter);

        Assert.Same(application.LoadGameScreen, application.CurrentScreen);
        Assert.Equal("This save can't be loaded by this version of the game", application.LoadGameScreen.Status);
        Assert.Null(application.Game);
    }

    [Fact]
    public void LeavingAGame_DisposesItsScreens()
    {
        ApplicationScreen application = PlayAlone();
        TestRenderer main = (TestRenderer)application.RootScreen.MainScreen.Renderer;
        TestRenderer map = (TestRenderer)((IScreenSurface)application.RootScreen.MainScreen.MapScreen.ContainedScreen.Children[0]).Renderer;

        Leave(application);

        Assert.True(main.IsDisposed);
        Assert.True(map.IsDisposed);
        Assert.False(((TestRenderer)application.StartMenuScreen.Renderer).IsDisposed);
    }

    [Fact]
    public void NewGame_AsksTheServerToStartItOnce()
    {
        RecordingLogger logger = new RecordingLogger();
        ApplicationScreen application = new ApplicationScreen(logger, _savesDirectory, _discovery, startingTimeMode: TimeMode.TurnBased);
        _applications.Add(application);

        Press(application, Keys.N);
        FinishCreation(application);
        Until(() => application.CurrentScreen == application.RootScreen, "the game");
        for (int i = 0; i < 20; i++)
        {
            application.Update(Frame);
            Thread.Sleep(5);
        }

        Assert.DoesNotContain(logger.Messages, x => x.Contains("StartGame"));
    }

    private class RecordingLogger : Logger
    {
        private readonly List<string> _messages = new List<string>();

        public List<string> Messages
        {
            get { lock (_messages) return _messages.ToList(); }
        }

        public void Log(LogLevel level, string message)
        {
            lock (_messages) _messages.Add(message);
        }
    }

    [Fact]
    public void JoinScreen_ListsTheHostedGamesOnTheNetwork_AndChoosingOneJoinsIt()
    {
        (ApplicationScreen host, int port) = Host();
        ApplicationScreen guest = Create();

        Press(guest, Keys.J);
        Until(() => guest.JoinScreen.LanGames.Any(x => x.Announcement.TcpPort == port), "the hosted game in the list");
        GameAnnouncement announcement = guest.JoinScreen.LanGames.Single(x => x.Announcement.TcpPort == port).Announcement;
        Assert.Equal("Ana", announcement.Name);
        Assert.True(announcement.InLobby);
        Assert.Equal(1, announcement.Players);
        Assert.Equal(OnlineGame.MaxPlayers, announcement.MaxPlayers);
        Assert.True(OnlineGame.IsCompatible(announcement));
        Assert.Contains("Ana's game", ScreenText.All(guest.JoinScreen));

        while (guest.JoinScreen.SelectedGame?.Announcement.TcpPort != port)
            Press(guest, Keys.Down);
        Assert.Equal(port.ToString(), guest.JoinScreen.PortField.Text);
        Assert.Equal(guest.JoinScreen.SelectedGame.Address.ToString(), guest.JoinScreen.AddressField.Text);
        guest.JoinScreen.NameField.Text = "Bo";
        Press(guest, Keys.Enter);

        Until(() => host.Game.JoinRequests.Pending.Count == 1, "the join request");
        Assert.Equal("Bo", host.Game.JoinRequests.Pending[0].Request.PlayerName);
    }

    [Fact]
    public void HostedGame_OnceStarted_IsAnnouncedAsPlaying()
    {
        (ApplicationScreen host, int port) = Host();
        Press(host, Keys.Enter);
        Until(() => host.CurrentScreen == host.RootScreen, "the game");
        ApplicationScreen guest = Create();

        Press(guest, Keys.J);
        Until(() => guest.JoinScreen.LanGames.Any(x => x.Announcement.TcpPort == port && !x.Announcement.InLobby), "the game playing");

        Assert.Contains("Playing", ScreenText.All(guest.JoinScreen));
    }

    [Fact]
    public void LeavingTheJoinScreen_StopsSearching()
    {
        (ApplicationScreen _, int port) = Host();
        ApplicationScreen guest = Create();
        Press(guest, Keys.J);
        Until(() => guest.JoinScreen.LanGames.Any(x => x.Announcement.TcpPort == port), "the hosted game in the list");

        Press(guest, Keys.Escape);

        Assert.Empty(guest.JoinScreen.LanGames);
        Press(guest, Keys.J);
        Assert.Contains("Looking for games", ScreenText.All(guest.JoinScreen));
    }

    //A server with no player of its own, as ConsoleRoguelike.Server runs it, letting everyone in.
    private async Task<(GameServer Server, int Port)> StartDedicatedServerAsync()
    {
        GameServerSettings settings = new GameServerSettings(OnlineGame.BuildFingerprint) { EndsWhenHostLeaves = false, StartingTimeMode = TimeMode.TurnBased };
        WorldGenerator generator = new WorldGenerator();
        GameServer server = new GameServer(new TcpTransport("0.0.0.0", 0), settings, names => generator.Generate(names), new GameTypeNames(typeof(Hero).Assembly), new AcceptEveryoneApprover());
        int port = ((TcpTransportListener)server.Start()).Port;
        _dedicatedServers.Add(server);
        await Task.CompletedTask;
        return (server, port);
    }

    [Fact]
    public async Task OnADedicatedServer_WhoeverLeadsTheLobbyStartsTheGame()
    {
        (GameServer _, int port) = await StartDedicatedServerAsync();
        ApplicationScreen ana = Join(port, "Ana");
        Until(() => ana.CurrentScreen == ana.LobbyScreen && ana.Game.Client.Lobby is not null, "Ana in the lobby");
        ApplicationScreen bo = Join(port, "Bo");
        Until(() => bo.CurrentScreen == bo.LobbyScreen && bo.Game.Client.Lobby?.Players.Count == 2, "Bo in the lobby");

        Assert.Equal(PlayerRole.Guest, ana.Game.Role);
        Assert.True(ana.LobbyScreen.IsLobbyHost);
        Assert.False(bo.LobbyScreen.IsLobbyHost);
        Assert.Null(ana.LobbyScreen.JoinRequestsScreen);
        Assert.Contains("[Enter] Start the game", ScreenText.All(ana.LobbyScreen));
        Assert.Contains("[R] Ready", ScreenText.All(bo.LobbyScreen));

        Press(ana, Keys.Escape);
        Until(() => bo.LobbyScreen.IsLobbyHost, "Bo leading the lobby");
        Assert.Contains("[Enter] Start the game", ScreenText.All(bo.LobbyScreen));
        Press(bo, Keys.Enter);

        Until(() => bo.CurrentScreen == bo.RootScreen, "the game");
        Assert.Equal("Bo", bo.RootScreen.Session.Hero.Name);
    }

    private void SaveWithTheHostDead(string name)
    {
        World world = new WorldGenerator().Generate(new List<string> { "Ana", "Bo" });
        bool wasTheirTurn = world.CurrentCharacter() == world.Players[0];
        world.Players[0].Die(world, new EventBag());
        if (wasTheirTurn)
            world.AdvanceTurn();
        WorldState state = world.CaptureState() with
        {
            PlayerCharacters = new Dictionary<string, Guid> { ["Ana"] = world.Players[0].Id, ["Bo"] = world.Players[1].Id },
        };
        OnlineGame.CreateSaveFolder(_savesDirectory).Save(name, false, "Ana", new List<string> { "Ana", "Bo" }, state);
    }

    private int LoadIntoTheLobby(ApplicationScreen host)
    {
        int port = FreePort();
        Press(host, Keys.L);
        host.LoadGameScreen.PortField.Text = port.ToString();
        Press(host, Keys.Enter);
        Until(() => host.CurrentScreen == host.LobbyScreen && host.Game.Client.Lobby?.Players.Any(x => x.CharacterId is not null) == true, "the saved game's lobby");
        return port;
    }

    [Fact]
    public void GameWaitingForTheLiving_SavedAndLoaded_StartsOnceALivingCharacterIsChosen()
    {
        SaveWithTheHostDead("Fallen");
        ApplicationScreen host = Create();
        int port = LoadIntoTheLobby(host);
        Until(() => host.LobbyScreen.Status == "Someone has to choose a living character to start", "the lobby saying why it can't start");

        ApplicationScreen guest = Join(port);
        Until(() => host.Game.JoinRequests.Pending.Count == 1, "the join request");
        Press(host, Keys.F1);
        Until(() => guest.CurrentScreen == guest.LobbyScreen && guest.Game.Client.Lobby?.Players.Any(x => x.Name == "Bo" && x.CharacterId is not null) == true, "the guest with the living character");
        Press(guest, Keys.R);
        Until(() => host.LobbyScreen.Status == "Everyone is ready", "the guest ready");
        Press(host, Keys.Enter);
        Until(() => host.CurrentScreen == host.RootScreen && guest.CurrentScreen == guest.RootScreen, "the game");

        Leave(guest);
        Until(() => GameScreens.LogText(host.RootScreen).Contains("The game waits"), "the game saying that it waits");
        int round = host.RootScreen.World.CurrentRound;
        Assert.Contains("Waiting for players", ScreenText.All(host.RootScreen.MainScreen.InhabitantInfoScreen));

        Save(host, "Waiting");
        Assert.Equal(round, host.RootScreen.World.CurrentRound);
        Leave(host);
        LoadIntoTheLobby(host);
        Until(() => host.LobbyScreen.Status == "Someone has to choose a living character to start", "the lobby of the new save saying why");
        Press(host, Keys.Enter);
        host.Update(Frame);
        Assert.Same(host.LobbyScreen, host.CurrentScreen);

        Press(host, Keys.C);
        Until(() => host.CurrentScreen != host.LobbyScreen, "the choice of character");
        Press(host, Keys.Down);
        Press(host, Keys.Enter);
        Until(() => host.CurrentScreen == host.LobbyScreen && host.LobbyScreen.Status == "Everyone is ready", "the living character chosen");
        Press(host, Keys.Enter);
        Until(() => host.CurrentScreen == host.RootScreen && host.RootScreen.Session.IsMyTurn, "playing the living character");

        Assert.Equal("Bo", host.RootScreen.Session.Hero.Name);
        Assert.IsType<DefaultState>(host.RootScreen.MainScreen.State);
        host.RootScreen.Session.SubmitAction(new PassAction());
        Until(() => host.RootScreen.World.CurrentRound > round, "the game going on");
    }

    [Fact]
    public void Resync_IgnoresTheKeysHeldUntilTheyAreReleased()
    {
        ApplicationScreen application = PlayAlone();
        RootScreen previous = application.RootScreen;
        Until(() => previous.Session.IsMyTurn, "the hero's turn");
        KeyboardInput.Hold(TimeSpan.FromMilliseconds(16), Keys.I);

        //Only in this copy of the world, so the next update doesn't match the server's.
        TileMap map = previous.World.CurrentMap;
        map.SetTile(0, 0, map.GetTile(0, 0) == Tile.StoneWall ? Tile.StoneFloor : Tile.StoneWall);
        previous.Session.SubmitAction(new PassAction());
        Until(() => application.RootScreen != previous, "the resync");
        for (int i = 0; i < 20; i++)
        {
            application.RootScreen.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(100), Keys.I));
        }
        Assert.Same(application.RootScreen.MainScreen, application.RootScreen.ActiveScreen);

        application.RootScreen.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(16)));
        application.RootScreen.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(16), Keys.I));
        KeyboardInput.Hold(TimeSpan.FromMilliseconds(16));
        Assert.Same(application.RootScreen.InventoryScreen, application.RootScreen.ActiveScreen);
    }
}
