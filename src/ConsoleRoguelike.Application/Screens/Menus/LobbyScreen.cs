using ConsoleRoguelike.Application.Presentation.Identities.Players;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Application.Screens.Utils;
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

    public delegate void OnLeaveSignalEvent();
    public event OnLeaveSignalEvent OnLeaveSignal;
    public event Action OnCharacterSignal;

    private readonly OnlineGame _game;
    private readonly ScreenSurface _playersSurface;
    private readonly ScreenSurface _bansSurface;
    private readonly ButtonBox _readyButton;
    private readonly ButtonBox _startButton;
    private readonly ButtonBox _characterButton;
    private readonly ButtonBox _versionsButton;
    private int _selectedBan;
    private int _firstVisibleBan;

    public JoinRequestsScreen JoinRequestsScreen { get; }
    public bool IsReady { get; private set; }

    /// <summary>
    /// Whether this player leads the lobby, and so starts the game.
    /// </summary>
    public bool IsLobbyHost => _game.IsHost || Me(_game.Client.Lobby?.Players)?.IsHost == true;

    public LobbyScreen(OnlineGame game) : base(GameTexts.Instance.Get("menu-lobby-title"))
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
            _versionsButton = AddButton(GetVersionButtonText(), buttonsTop - 4, ToggleVersionCheck);
            _versionsButton.Position = new Point(2, buttonsTop - 4);
        }
        //Both, since on a dedicated server this player can become the host: only the one that applies is shown.
        _startButton = AddButton(GameTexts.Instance.Get("menu-lobby-start"), buttonsTop, Start);
        _readyButton = AddButton(GameTexts.Instance.Get("menu-lobby-ready"), buttonsTop, ToggleReady);
        _characterButton = AddButton(GameTexts.Instance.Get("menu-lobby-create-character"), buttonsTop - 4, () => OnCharacterSignal?.Invoke());
        AddButton(GameTexts.Instance.Get("menu-lobby-leave"), buttonsTop + 4, Leave);

        Refresh();
    }

    private void PrintLoadedSave(int y)
    {
        ContainedScreen.Print(2, y, GameTexts.Instance.Get("menu-lobby-loaded", ("save", _game.LoadedSave.Name)), Color.White);
        ContainedScreen.Print(4, y + 1, string.Join(", ", _game.LoadedSave.Players), Color.AnsiCyanBright);
        ContainedScreen.Print(2, y + 2, GameTexts.Instance.Get("menu-lobby-loaded-note"), Color.Gray);
    }

    //The addresses of this computer others can use, with the port: on a local network, one of these.
    private void PrintHostInfo(int y)
    {
        ContainedScreen.Print(2, y, GameTexts.Instance.Get("menu-lobby-addresses"), Color.White);
        List<string> addresses = GetLocalAddresses();
        for (int i = 0; i < addresses.Count; i++)
        {
            ContainedScreen.Print(4, y + 1 + i, GameTexts.Instance.Get("menu-lobby-address", ("address", addresses[i]), ("port", _game.Port)), Color.AnsiCyanBright);
        }
        ContainedScreen.Print(2, y + 2 + addresses.Count, GameTexts.Instance.Get("menu-lobby-firewall"), Color.Gray);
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
        DrawPlayers(players, lobby?.SavedParty?.Count ?? PlayerIdentityProvider.Slots);

        if (_game.IsHost)
        {
            JoinRequestsScreen.UpdateView();
            DrawBans();
        }

        bool leads = IsLobbyHost;
        LobbyPlayer me = Me(players);
        bool hasCharacter = lobby?.RequiresCharacter != true || me?.CharacterId is not null;
        _characterButton.IsVisible = lobby?.RequiresCharacter == true && !lobby.InGame;
        _characterButton.Text = GameTexts.Instance.Get(lobby?.SavedParty is not null ? "menu-lobby-choose-character"
            : me?.CharacterId is null ? "menu-lobby-create-character" : "menu-lobby-edit-character");
        _readyButton.IsEnabled = hasCharacter;
        _startButton.IsVisible = leads;
        _readyButton.IsVisible = !leads;
        if (leads)
        {
            bool everyoneReady = lobby is { InGame: false } &&
                                 players.All(x => (!lobby.RequiresCharacter || x.CharacterId is not null) && (x.IsHost || x.Ready));
            bool canStart = everyoneReady && HasLivingCharacter(lobby);
            _startButton.IsEnabled = canStart;
            if (canStart)
                SetStatus(GameTexts.Instance.Get("menu-lobby-everyone-ready"), Color.AnsiGreenBright);
            else if (everyoneReady)
                SetStatus(GameTexts.Instance.Get("menu-lobby-living-needed"), Color.AnsiYellowBright);
            else
                SetStatus(GameTexts.Instance.Get("menu-lobby-waiting-players"), Color.White);
        }
        else
        {
            IsReady = me?.Ready ?? IsReady;
            _readyButton.Text = GameTexts.Instance.Get(IsReady ? "menu-lobby-not-ready" : "menu-lobby-ready");
            SetStatus(GameTexts.Instance.Get(hasCharacter ? "menu-lobby-waiting-host" : "menu-lobby-character-needed"), Color.White);
        }
        if (_game.Client.CharacterChoice is { RequestId: 0, Error: { } error })
            SetStatus(ErrorTexts.Get(error), Color.AnsiRedBright);
    }

    //A saved game needs someone who can play it. New characters are always alive.
    private static bool HasLivingCharacter(LobbyState lobby)
    {
        return lobby.SavedParty is null || lobby.SavedParty.Any(character => !character.IsDead && lobby.Players.Any(x => x.CharacterId == character.Id));
    }

    private LobbyPlayer Me(List<LobbyPlayer> players)
    {
        return players?.FirstOrDefault(x => x.PlayerId == _game.Client.PlayerId);
    }

    private void DrawPlayers(List<LobbyPlayer> players, int capacity)
    {
        _playersSurface.Clear();
        _playersSurface.Print(0, 0, GameTexts.Instance.Get("menu-lobby-players", ("count", players.Count), ("capacity", capacity)), Color.White);
        for (int i = 0; i < players.Count; i++)
        {
            LobbyPlayer player = players[i];
            int y = i + 2;
            Color color = GameIdentities.Instance.PlayerIdentityProvider.GetColor(i);
            _playersSurface.SetGlyph(0, y, PlayerSymbol, color);
            _playersSurface.Print(2, y, player.Name, color);

            string state = GameTexts.Instance.Get(player.IsHost ? "menu-lobby-state-host" : player.Ready ? "menu-lobby-state-ready" : "menu-lobby-state-not-ready");
            Color stateColor = player.IsHost || player.Ready ? Color.AnsiGreenBright : Color.Gray;
            _playersSurface.Print(25, y, state, stateColor);
            _playersSurface.Print(36, y, player.CharacterName ?? GameTexts.Instance.Get(player.Connected ? "menu-lobby-choosing" : "menu-lobby-away"), Color.Gray);
            if (player.PlayerId == _game.Client.PlayerId)
                _playersSurface.Print(61, y, GameTexts.Instance.Get("menu-lobby-you"), Color.Gray);
        }
    }

    private void DrawBans()
    {
        IReadOnlyList<string> bans = _game.JoinRequests.Bans.Addresses;
        _selectedBan = Math.Clamp(_selectedBan, 0, Math.Max(bans.Count - 1, 0));

        _bansSurface.Clear();
        _bansSurface.Print(0, 0, GameTexts.Instance.Get("menu-lobby-bans"), Color.White);
        int visibleRows = _bansSurface.Height - 4;
        int first = _firstVisibleBan = ScrollViewport.ClampTop(_firstVisibleBan, visibleRows, bans.Count);
        SetScrollbar(first, visibleRows, bans.Count, ScrollBansTo, ContainedScreen.Position.Y + _bansSurface.Position.Y + 2);
        if (bans.Count == 0)
        {
            _bansSurface.Print(0, 2, GameTexts.Instance.Get("menu-lobby-no-bans"), Color.Gray);
            return;
        }

        int shown = Math.Min(bans.Count, visibleRows);
        for (int i = 0; i < shown; i++)
        {
            int index = first + i;
            bool selected = index == _selectedBan;
            _bansSurface.Print(0, i + 2, $"{(selected ? '>' : ' ')} {bans[index]}", selected ? Color.White : Color.Gray);
        }
        _bansSurface.Print(0, _bansSurface.Height - 1, GameTexts.Instance.Get("menu-lobby-bans-keys"), Color.Yellow);
    }

    private void ScrollBansTo(int row)
    {
        _firstVisibleBan = row;
        DrawBans();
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
        if (!_readyButton.IsEnabled)
            return;
        IsReady = !IsReady;
        _ = _game.Client.SetReadyAsync(IsReady);
        Refresh();
    }

    private string GetVersionButtonText()
    {
        return GameTexts.Instance.Get(_game.Server.AllowDifferentVersions ? "menu-host-different-versions-on" : "menu-host-different-versions-off");
    }

    private void ToggleVersionCheck()
    {
        _game.Server.AllowDifferentVersions = !_game.Server.AllowDifferentVersions;
        _versionsButton.Text = GetVersionButtonText();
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

        if (keyboard.IsKeyPressed(Keys.C) && _characterButton.IsVisible)
        {
            OnCharacterSignal?.Invoke();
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
        else if (keyboard.IsKeyPressed(Keys.F4))
            ToggleVersionCheck();
        else if (keyboard.IsKeyPressed(Keys.Up))
        {
            _selectedBan--;
            KeepSelectedBanVisible();
        }
        else if (keyboard.IsKeyPressed(Keys.Down))
        {
            _selectedBan++;
            KeepSelectedBanVisible();
        }
        else if (keyboard.IsKeyPressed(Keys.Delete) && SelectedBan is not null)
            _game.JoinRequests.Bans.Unban(SelectedBan);
        else
            return false;

        Refresh();
        return true;
    }

    private void KeepSelectedBanVisible()
    {
        _selectedBan = Math.Clamp(_selectedBan, 0, Math.Max(_game.JoinRequests.Bans.Addresses.Count - 1, 0));
        int visibleRows = _bansSurface.Height - 4;
        _firstVisibleBan = ScrollViewport.KeepRowVisible(_firstVisibleBan, _selectedBan, visibleRows);
    }
}
