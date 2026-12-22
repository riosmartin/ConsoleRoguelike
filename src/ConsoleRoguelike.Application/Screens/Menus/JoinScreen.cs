using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Networking.Discovery;
using ConsoleRoguelike.Application.Screens.Utils;
using SadConsole.Input;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// Joining a game: the games found on the local network, the player's name, and the host's address and port. Choosing a game from the
/// list fills its address and port; any other host can be written in. While it connects, going back cancels it.
/// </summary>
public class JoinScreen : BaseMenuScreen
{
    public const string DefaultAddress = "127.0.0.1";
    private const int ListTop = 1;
    private const int ShownGames = 8;

    public delegate void OnJoinSignalEvent(string playerName, string address, int port);
    public delegate void OnBackSignalEvent();
    public event OnJoinSignalEvent OnJoinSignal;
    public event OnBackSignalEvent OnBackSignal;

    private readonly ScreenSurface _gamesSurface;
    private List<DiscoveredGame> _games = new List<DiscoveredGame>();
    private (string Address, int Port)? _selected;
    private int _firstVisible;

    public TextBox NameField { get; }
    public TextBox AddressField { get; }
    public TextBox PortField { get; }
    public IReadOnlyList<DiscoveredGame> LanGames => _games;

    /// <summary>
    /// The game chosen from the list, if it is still there.
    /// </summary>
    public DiscoveredGame SelectedGame => _games.FirstOrDefault(x => _selected == Key(x));

    public JoinScreen() : base(GameTexts.Instance.Get("menu-join-title"))
    {
        _gamesSurface = new ScreenSurface(ContainedScreen.Width - 8, ShownGames + 3);
        _gamesSurface.Position = new Point(4, ListTop);
        _gamesSurface.UseMouse = false;
        ContainedScreen.Children.Add(_gamesSurface);

        int y = ListTop + ShownGames + 5;
        NameField = AddTextField(GameTexts.Instance.Get("menu-name"), y, string.Empty, MenuInput.MaxNameLength);
        AddressField = AddTextField(GameTexts.Instance.Get("menu-address"), y + 2, DefaultAddress, 253);
        PortField = AddTextField(GameTexts.Instance.Get("menu-port"), y + 4, OnlineGame.DefaultPort.ToString(), 5);
        AddButton(GameTexts.Instance.Get("menu-join-confirm"), y + 8, Join);
        AddButton(GameTexts.Instance.Get("menu-back"), y + 12, Back);
        DrawGames();
    }

    private static (string Address, int Port) Key(DiscoveredGame game)
    {
        return (game.Address.ToString(), game.Announcement.TcpPort);
    }

    /// <summary>
    /// Shows the games found on the local network now. The chosen one stays chosen while it is found.
    /// </summary>
    public void SetLanGames(List<DiscoveredGame> games)
    {
        List<DiscoveredGame> previous = _games;
        _games = games ?? throw new ArgumentNullException(nameof(games));
        if (!previous.Select(Key).SequenceEqual(_games.Select(Key)) || !previous.Select(x => x.Announcement).SequenceEqual(_games.Select(x => x.Announcement)))
            DrawGames();
    }

    private void DrawGames()
    {
        _gamesSurface.Clear();
        _gamesSurface.Print(0, 0, GameTexts.Instance.Get("menu-join-lan-games"), Color.White);
        int first = _firstVisible = ScrollViewport.ClampTop(_firstVisible, ShownGames, _games.Count);
        SetScrollbar(first, ShownGames, _games.Count, ScrollTo, ContainedScreen.Position.Y + _gamesSurface.Position.Y + 2);
        if (_games.Count == 0)
        {
            _gamesSurface.Print(0, 2, GameTexts.Instance.Get("menu-join-searching"), Color.Gray);
            return;
        }

        for (int i = 0; i < Math.Min(ShownGames, _games.Count - first); i++)
        {
            DiscoveredGame game = _games[first + i];
            bool isSelected = _selected == Key(game);
            Color color = isSelected ? Color.White : Color.Gray;
            GameAnnouncement announcement = game.Announcement;
            int row = i + 2;
            _gamesSurface.Print(0, row, isSelected ? ">" : " ", color);
            _gamesSurface.Print(2, row, Fit(GetName(announcement), 34), color);
            _gamesSurface.Print(38, row, $"{game.Address}:{announcement.TcpPort}", color);
            _gamesSurface.Print(62, row, $"{announcement.Players}/{announcement.MaxPlayers}", color);
            _gamesSurface.Print(69, row, GameTexts.Instance.Get(announcement.InLobby ? "menu-join-in-lobby" : "menu-join-playing"), color);
            if (!OnlineGame.IsCompatible(announcement))
            {
                string versionText = GameTexts.Instance.Get(announcement.AllowDifferentVersions ? "menu-join-another-version-allowed" : "menu-join-another-version");
                _gamesSurface.Print(84, row, versionText, announcement.AllowDifferentVersions ? Color.Yellow : Color.AnsiRedBright);
            }
        }
        _gamesSurface.Print(0, ShownGames + 2, GameTexts.Instance.Get("menu-join-keys"), Color.Yellow);
    }

    private static string GetName(GameAnnouncement announcement)
    {
        if (!announcement.IsPlayerName)
            return announcement.Name;

        return announcement.Name.Length == 0 ? GameTexts.Instance.Get("menu-join-game-of-someone") : GameTexts.Instance.Get("menu-join-game-of", ("player", announcement.Name));
    }

    private static string Fit(string text, int width)
    {
        return text.Length <= width ? text : text.Substring(0, Math.Max(width - 3, 0)) + "...";
    }

    private void ScrollTo(int row)
    {
        _firstVisible = row;
        DrawGames();
    }

    //Choosing a game writes its address and port in the fields, which are what joining uses.
    private void Choose(int offset)
    {
        int index = Math.Clamp(_games.FindIndex(x => _selected == Key(x)) + offset, 0, _games.Count - 1);
        if (_selected is null)
            index = offset > 0 ? 0 : _games.Count - 1;

        DiscoveredGame game = _games[index];
        _selected = Key(game);
        _firstVisible = ScrollViewport.KeepRowVisible(_firstVisible, index, ShownGames);
        AddressField.Text = game.Address.ToString();
        AddressField.CaretPosition = AddressField.Text.Length;
        PortField.Text = game.Announcement.TcpPort.ToString();
        PortField.CaretPosition = PortField.Text.Length;
        DrawGames();
    }

    private void Join()
    {
        if (!MenuInput.TryGetName(NameField.Text, out string name, out string nameError))
        {
            SetStatus(nameError, Color.AnsiRedBright);
            return;
        }
        string address = (AddressField.Text ?? string.Empty).Trim();
        if (address.Length == 0)
        {
            SetStatus(GameTexts.Instance.Get("menu-join-address-missing"), Color.AnsiRedBright);
            return;
        }
        if (!MenuInput.TryGetPort(PortField.Text, out int port, out string portError))
        {
            SetStatus(portError, Color.AnsiRedBright);
            return;
        }

        OnJoinSignal?.Invoke(name, address, port);
    }

    private void Back()
    {
        OnBackSignal?.Invoke();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Enter))
            Join();
        else if (keyboard.IsKeyPressed(Keys.Escape))
            Back();
        else if (keyboard.IsKeyPressed(Keys.Up) && _games.Count > 0)
            Choose(-1);
        else if (keyboard.IsKeyPressed(Keys.Down) && _games.Count > 0)
            Choose(1);
        else
            return ProcessTextFields(keyboard);

        return true;
    }
}
