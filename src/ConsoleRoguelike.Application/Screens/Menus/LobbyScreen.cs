using ConsoleRoguelike.Application.Presentation.Identities.Players;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Multiplayer.Messages;
using SadConsole.Input;
using SadConsole.UI.Controls;
using System.Net;
using System.Net.Sockets;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// The players waiting for a game, in their slot colours, and whether they are ready. Everyone but the host says when they are ready,
/// and the host starts the game when they all are. The host is whoever leads the lobby: the player running the server or, on a dedicated
/// server, the one the server chose, which can change. A player running the server also sees how others can join, the join requests
/// and the bans.
/// </summary>
public class LobbyScreen : BaseMenuScreen
{
    private const int PlayersTop = 2;
    private const char PlayerSymbol = (char)288;
    private const string FirewallNote = "If the firewall asks, allow the game on private networks, or nobody will reach it.";

    public delegate void OnLeaveSignalEvent();
    public event OnLeaveSignalEvent OnLeaveSignal;

    private readonly OnlineGame _game;
    private readonly ScreenSurface _playersSurface;
    private readonly ScreenSurface _bansSurface;
    private readonly ButtonBox _readyButton;
    private readonly ButtonBox _startButton;
    private int _selectedBan;

    public JoinRequestsScreen JoinRequestsScreen { get; }
    public bool IsReady { get; private set; }

    /// <summary>
    /// Whether this player leads the lobby, and so starts the game.
    /// </summary>
    public bool IsLobbyHost => _game.IsHost || Me(_game.Client.Lobby?.Players)?.IsHost == true;

    public LobbyScreen(OnlineGame game) : base("LOBBY")
    {
        _game = game ?? throw new ArgumentNullException(nameof(game));

        _playersSurface = new ScreenSurface(CenterX - 4, PlayerIdentityProvider.Slots + 2);
        _playersSurface.Position = new Point(2, PlayersTop);
        _playersSurface.UseMouse = false;
        ContainedScreen.Children.Add(_playersSurface);

        int buttonsTop = ContainedScreen.Height - 14;
        if (game.IsHost)
        {
            JoinRequestsScreen = new JoinRequestsScreen(game.JoinRequests);
            JoinRequestsScreen.Position = new Point(CenterX + 4, PlayersTop - 1);
            ContainedScreen.Children.Add(JoinRequestsScreen);

            _bansSurface = new ScreenSurface(JoinRequestsScreen.Width, buttonsTop - JoinRequestsScreen.Position.Y - JoinRequestsScreen.Height - 2);
            _bansSurface.Position = new Point(CenterX + 4, JoinRequestsScreen.Position.Y + JoinRequestsScreen.Height + 1);
            _bansSurface.UseMouse = false;
            ContainedScreen.Children.Add(_bansSurface);

            int infoTop = PlayersTop + PlayerIdentityProvider.Slots + 3;
            if (game.LoadedSave is not null)
            {
                PrintLoadedSave(infoTop);
                infoTop += 4;
            }
            PrintHostInfo(infoTop);
        }
        //Both, since on a dedicated server this player can become the host: only the one that applies is shown.
        _startButton = AddButton("[Enter] Start the game", buttonsTop, Start);
        _readyButton = AddButton("[R] Ready", buttonsTop, ToggleReady);
        AddButton("[Esc] Leave", buttonsTop + 4, Leave);

        Refresh();
    }

    //Only the save's players can join, and the characters of those who don't pass their turns until they do.
    private void PrintLoadedSave(int y)
    {
        ContainedScreen.Print(2, y, $"Loaded game '{_game.LoadedSave.Name}'. Only its players can join:", Color.White);
        ContainedScreen.Print(4, y + 1, string.Join(", ", _game.LoadedSave.Players), Color.AnsiCyanBright);
        ContainedScreen.Print(2, y + 2, "The characters of those who don't join pass their turns until they do.", Color.Gray);
    }

    //The addresses of this computer others can use, with the port: on a local network, one of these.
    private void PrintHostInfo(int y)
    {
        ContainedScreen.Print(2, y, "Others join with one of these addresses:", Color.White);
        List<string> addresses = GetLocalAddresses();
        for (int i = 0; i < addresses.Count; i++)
        {
            ContainedScreen.Print(4, y + 1 + i, $"{addresses[i]}  port {_game.Port}", Color.AnsiCyanBright);
        }
        ContainedScreen.Print(2, y + 2 + addresses.Count, FirewallNote, Color.Gray);
    }

    private static List<string> GetLocalAddresses()
    {
        try
        {
            List<string> addresses = Dns.GetHostAddresses(Dns.GetHostName())
                                        .Where(x => x.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(x))
                                        .Select(x => x.ToString())
                                        .Distinct()
                                        .Take(4)
                                        .ToList();
            return addresses.Count > 0 ? addresses : new List<string> { "127.0.0.1" };
        }
        catch (SocketException)
        {
            return new List<string> { "127.0.0.1" };
        }
    }

    /// <summary>
    /// Shows the lobby as the client has it now. It changes with messages from the server, so this is called every frame.
    /// </summary>
    public void Refresh()
    {
        LobbyState lobby = _game.Client.Lobby;
        List<LobbyPlayer> players = lobby?.Players ?? new List<LobbyPlayer>();
        DrawPlayers(players);

        if (_game.IsHost)
        {
            JoinRequestsScreen.UpdateView();
            DrawBans();
        }

        bool leads = IsLobbyHost;
        _startButton.IsVisible = leads;
        _readyButton.IsVisible = !leads;
        if (leads)
        {
            bool everyoneReady = players.Where(x => !x.IsHost).All(x => x.Ready);
            _startButton.IsEnabled = everyoneReady;
            SetStatus(everyoneReady ? "Everyone is ready" : "Waiting for everyone to be ready", everyoneReady ? Color.AnsiGreenBright : Color.White);
        }
        else
        {
            IsReady = Me(players)?.Ready ?? IsReady;
            _readyButton.Text = IsReady ? "[R] Not ready" : "[R] Ready";
            SetStatus("Waiting for the host to start the game", Color.White);
        }
    }

    private LobbyPlayer Me(List<LobbyPlayer> players)
    {
        return players?.FirstOrDefault(x => x.PlayerId == _game.Client.PlayerId);
    }

    private void DrawPlayers(List<LobbyPlayer> players)
    {
        _playersSurface.Clear();
        _playersSurface.Print(0, 0, $"Players ({players.Count}/{PlayerIdentityProvider.Slots})", Color.White);
        for (int i = 0; i < players.Count; i++)
        {
            LobbyPlayer player = players[i];
            int y = i + 2;
            Color color = GameIdentities.Instance.PlayerIdentityProvider.GetColor(i);
            _playersSurface.SetGlyph(0, y, PlayerSymbol, color);
            _playersSurface.Print(2, y, player.Name, color);

            string state = player.IsHost ? "Host" : player.Ready ? "Ready" : "Not ready";
            Color stateColor = player.IsHost || player.Ready ? Color.AnsiGreenBright : Color.Gray;
            _playersSurface.Print(25, y, state, stateColor);
            if (!player.Connected)
                _playersSurface.Print(36, y, "Away", GameIdentities.Instance.PlayerIdentityProvider.GetAwayMarker().Color);
            if (player.PlayerId == _game.Client.PlayerId)
                _playersSurface.Print(42, y, "(you)", Color.Gray);
        }
    }

    private void DrawBans()
    {
        IReadOnlyList<string> bans = _game.JoinRequests.Bans.Addresses;
        _selectedBan = Math.Clamp(_selectedBan, 0, Math.Max(bans.Count - 1, 0));

        _bansSurface.Clear();
        _bansSurface.Print(0, 0, "Banned addresses", Color.White);
        if (bans.Count == 0)
        {
            _bansSurface.Print(0, 2, "Nobody is banned", Color.Gray);
            return;
        }

        int shown = Math.Min(bans.Count, _bansSurface.Height - 4);
        int first = Math.Clamp(_selectedBan - shown + 1, 0, bans.Count - shown);
        for (int i = 0; i < shown; i++)
        {
            int index = first + i;
            bool selected = index == _selectedBan;
            _bansSurface.Print(0, i + 2, $"{(selected ? '>' : ' ')} {bans[index]}", selected ? Color.White : Color.Gray);
        }
        _bansSurface.Print(0, _bansSurface.Height - 1, "[Up/Down] Select [Del] Unban", Color.Yellow);
    }

    public string SelectedBan
    {
        get
        {
            IReadOnlyList<string> bans = _game.JoinRequests?.Bans.Addresses;
            return bans is null || bans.Count == 0 ? null : bans[Math.Clamp(_selectedBan, 0, bans.Count - 1)];
        }
    }

    private void Start()
    {
        if (IsLobbyHost && _startButton.IsEnabled)
            _ = _game.Client.StartGameAsync();
    }

    private void ToggleReady()
    {
        IsReady = !IsReady;
        _ = _game.Client.SetReadyAsync(IsReady);
        Refresh();
    }

    private void Leave()
    {
        OnLeaveSignal?.Invoke();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Escape))
        {
            Leave();
            return true;
        }

        if (_game.IsHost)
            return ProcessHostKeyboard(keyboard);

        if (keyboard.IsKeyPressed(Keys.Enter) && IsLobbyHost)
        {
            Start();
            return true;
        }
        if (keyboard.IsKeyPressed(Keys.R) && !IsLobbyHost)
        {
            ToggleReady();
            return true;
        }
        return false;
    }

    private bool ProcessHostKeyboard(Keyboard keyboard)
    {
        if (JoinRequestsScreen.HandleKeyboard(keyboard))
            return true;

        if (keyboard.IsKeyPressed(Keys.Enter))
            Start();
        else if (keyboard.IsKeyPressed(Keys.Up))
            _selectedBan--;
        else if (keyboard.IsKeyPressed(Keys.Down))
            _selectedBan++;
        else if (keyboard.IsKeyPressed(Keys.Delete) && SelectedBan is not null)
            _game.JoinRequests.Bans.Unban(SelectedBan);
        else
            return false;

        Refresh();
        return true;
    }
}
