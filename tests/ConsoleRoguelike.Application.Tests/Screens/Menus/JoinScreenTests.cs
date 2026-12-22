using ConsoleRoguelike.Application.Screens.Menus;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Networking.Discovery;
using SadConsole.Input;
using System.Net;

namespace ConsoleRoguelike.Application.Tests.Screens.Menus;

/// <summary>
/// The games found on the local network in the join screen, and choosing one.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class JoinScreenTests
{
    private static DiscoveredGame Game(string name, string address, int port, bool compatible = true)
    {
        GameAnnouncement announcement = new GameAnnouncement(Guid.NewGuid(), name, GameProtocol.Version, compatible ? OnlineGame.BuildFingerprint : "other", 2, 8, port, true);
        return new DiscoveredGame(IPAddress.Parse(address), announcement, DateTime.UtcNow);
    }

    private readonly JoinScreen _screen;

    public JoinScreenTests()
    {
        HeadlessGameHost.Start();
        _screen = new JoinScreen();
    }

    [Fact]
    public void WithoutGames_SaysItIsLooking_AndTheArrowsMoveBetweenFields()
    {
        Assert.Contains("Looking for games", ScreenText.All(_screen));

        _screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));
        _screen.ProcessKeyboard(KeyboardInput.Press(Keys.D1));

        Assert.Equal(JoinScreen.DefaultAddress + "1", _screen.AddressField.Text);
    }

    [Fact]
    public void Games_AreListedWithTheirAddressPlayersAndState()
    {
        _screen.SetLanGames(new List<DiscoveredGame> { Game("Ana's game", "192.168.1.5", 47700), Game("Old game", "192.168.1.9", 47710, false) });

        string text = ScreenText.All(_screen);
        Assert.Contains("Ana's game", text);
        Assert.Contains("192.168.1.5:47700", text);
        Assert.Contains("2/8", text);
        Assert.Contains("In the lobby", text);
        Assert.Contains("Another version", text);
        Assert.Null(_screen.SelectedGame);
    }

    [Fact]
    public void Games_OfAPlayer_AreNamedAfterThePlayer()
    {
        DiscoveredGame ana = Game("Ana", "192.168.1.5", 47700);
        DiscoveredGame unnamed = Game(string.Empty, "192.168.1.6", 47700);
        DiscoveredGame dedicated = Game("Friday games", "192.168.1.7", 47700);

        _screen.SetLanGames(new List<DiscoveredGame>
        {
            ana with { Announcement = ana.Announcement with { IsPlayerName = true } },
            unnamed with { Announcement = unnamed.Announcement with { IsPlayerName = true } },
            dedicated
        });

        string text = ScreenText.All(_screen);
        Assert.Contains("Ana's game", text);
        Assert.Contains("Someone's game", text);
        Assert.Contains("Friday games ", text);
    }

    [Fact]
    public void Arrows_ChooseAGame_AndFillItsAddressAndPort()
    {
        _screen.SetLanGames(new List<DiscoveredGame> { Game("Ana's game", "192.168.1.5", 47700), Game("Bo's game", "192.168.1.6", 47800) });

        _screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));
        Assert.Equal("Ana's game", _screen.SelectedGame.Announcement.Name);
        _screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));
        _screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));

        Assert.Equal("Bo's game", _screen.SelectedGame.Announcement.Name);
        Assert.Equal("192.168.1.6", _screen.AddressField.Text);
        Assert.Equal("47800", _screen.PortField.Text);

        _screen.ProcessKeyboard(KeyboardInput.Press(Keys.Up));
        Assert.Equal("Ana's game", _screen.SelectedGame.Announcement.Name);
        Assert.Equal("47700", _screen.PortField.Text);
    }

    [Fact]
    public void ChosenGame_StaysChosenWhenTheListChanges()
    {
        _screen.SetLanGames(new List<DiscoveredGame> { Game("Ana's game", "192.168.1.5", 47700), Game("Bo's game", "192.168.1.6", 47800) });
        _screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));
        _screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));

        _screen.SetLanGames(new List<DiscoveredGame> { Game("Al's game", "192.168.1.4", 47700), Game("Ana's game", "192.168.1.5", 47700), Game("Bo's game", "192.168.1.6", 47800) });
        Assert.Equal("Bo's game", _screen.SelectedGame.Announcement.Name);

        _screen.SetLanGames(new List<DiscoveredGame> { Game("Ana's game", "192.168.1.5", 47700) });
        Assert.Null(_screen.SelectedGame);
        Assert.Equal("192.168.1.6", _screen.AddressField.Text);
    }

    [Fact]
    public void Scrollbar_FollowsTheSelectedGameAndDisappearsWhenTheListShrinks()
    {
        _screen.SetLanGames(Enumerable.Range(1, 16).Select(i => Game($"Game {i}", $"192.168.1.{i}", 47700)).ToList());
        int x = _screen.Width - 2;
        Assert.Equal(219, _screen.Surface[x, 4].Glyph);
        Assert.Equal(176, _screen.Surface[x, 11].Glyph);

        _screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));
        MouseInput.Drag(_screen, _screen, new Point(x, 4), new Point(x, 11));
        Assert.Contains("Game 16", ScreenText.All(_screen));
        Assert.Equal("Game 1", _screen.SelectedGame.Announcement.Name);
        Assert.Equal("192.168.1.1", _screen.AddressField.Text);

        for (int i = 0; i < 16; i++)
            _screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));
        Assert.Equal(176, _screen.Surface[x, 4].Glyph);
        Assert.Equal(219, _screen.Surface[x, 11].Glyph);

        _screen.SetLanGames(new List<DiscoveredGame>());
        Assert.Equal(Color.Black, _screen.Surface[x, 11].Foreground);
    }

    [Fact]
    public void Join_UsesTheFields()
    {
        List<(string Name, string Address, int Port)> joins = new List<(string, string, int)>();
        _screen.OnJoinSignal += (name, address, port) => joins.Add((name, address, port));
        _screen.SetLanGames(new List<DiscoveredGame> { Game("Ana's game", "192.168.1.5", 47700) });
        _screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));
        _screen.NameField.Text = "Bo";

        _screen.ProcessKeyboard(KeyboardInput.Press(Keys.Enter));

        Assert.Equal(new[] { ("Bo", "192.168.1.5", 47700) }, joins);
    }
}
