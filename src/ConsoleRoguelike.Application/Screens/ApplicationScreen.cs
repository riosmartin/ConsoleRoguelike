using ConsoleRoguelike.Application.Screens.Menus;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Application.Screens.Creation;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.Characters.Creation;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Multiplayer.Saves;
using ConsoleRoguelike.Multiplayer.Server;
using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Networking.Client;
using ConsoleRoguelike.Networking.Discovery;
using ConsoleRoguelike.Shared.Logging;
using Newtonsoft.Json;
using SadConsole.Input;
using System.Net.Sockets;

namespace ConsoleRoguelike.Application.Screens;

/// <summary>
/// The whole application: the start menu, loading, hosting and joining, the lobby, and the game (a <see cref="RootScreen"/>), one at a time.
/// Connecting and the messages from the server happen on other threads: this screen only looks at their results from its
/// <see cref="Update"/>, so every screen is changed on the game's thread.
/// </summary>
public class ApplicationScreen : ScreenObject, IAsyncDisposable
{
    public delegate void OnExitSignalEvent();

    /// <summary>
    /// Raised when the player chooses to exit the application.
    /// </summary>
    public event OnExitSignalEvent OnExitSignal;

    private readonly Logger _logger;
    private readonly string _bansPath;
    private readonly SaveGameFolder _saves;
    private readonly DiscoverySettings _discovery;
    private readonly GameSettings _settings;
    private readonly TimeMode? _startingTimeMode;

    //Games being left and searches being stopped, which finish in the background.
    private readonly List<Task> _closing = new List<Task>();
    private LanGameFinder _finder;
    private readonly Queue<Action> _deferred = new Queue<Action>();
    private BanList _bans;
    private Task<JoinResult> _joining;
    private Task<SaveGameInfo> _saving;
    private BaseMenuScreen _joiningFrom;
    private World _endedWorld;
    private bool _startRequested;
    private bool _openCharacterStep;
    private CharacterDraft _draft;
    private int? _draftSeed;
    private CharacterPickerScreen _picker;
    private Task<bool> _choiceSending;
    private int _choiceId;
    private WorldProperties _creationProperties;

    public StartMenuScreen StartMenuScreen { get; private set; }
    public HostScreen HostScreen { get; private set; }
    public JoinScreen JoinScreen { get; private set; }
    public LoadGameScreen LoadGameScreen { get; private set; }
    public WaitingScreen WaitingScreen { get; private set; }
    public LobbyScreen LobbyScreen { get; private set; }
    public CharacterCreationScreen CreationScreen { get; private set; }
    public RootScreen RootScreen { get; private set; }

    /// <summary>
    /// The game being joined or played, if any.
    /// </summary>
    public OnlineGame Game { get; private set; }

    public IScreenObject CurrentScreen { get; private set; }

    /// <param name="savesDirectory">The folder with the saves and, in <c>bans.json</c>, the addresses banned by this player when hosting.
    /// Without it nothing is saved, and bans are kept only in memory.</param>
    /// <param name="discovery">The UDP port hosted games are announced on and searched for. By default, <see cref="DiscoverySettings.DefaultPort"/>.</param>
    /// <param name="settings">Where the chosen language is kept. Without it, the choice lasts until the application closes.</param>
    public ApplicationScreen(Logger logger, string savesDirectory = null, DiscoverySettings discovery = null, GameSettings settings = null,
                             TimeMode? startingTimeMode = null)
    {
        _startingTimeMode = startingTimeMode;
        _settings = settings ?? new GameSettings();
        _discovery = discovery ?? new DiscoverySettings();
        _logger = logger ?? new NullLogger();
        _bansPath = savesDirectory is null ? null : Path.Combine(savesDirectory, "bans.json");
        _saves = savesDirectory is null ? null : OnlineGame.CreateSaveFolder(savesDirectory);

        CreateMenus();
        Show(StartMenuScreen);
    }

    private void CreateMenus()
    {
        StartMenuScreen = new StartMenuScreen();
        StartMenuScreen.OnNewGameSignal += StartSinglePlayer;
        StartMenuScreen.OnLoadSignal += ShowLoadGameScreen;
        StartMenuScreen.OnHostSignal += ShowHostScreen;
        StartMenuScreen.OnJoinSignal += () => Show(JoinScreen);
        StartMenuScreen.OnExitSignal += () => OnExitSignal?.Invoke();
        StartMenuScreen.OnLanguageSignal += () => _deferred.Enqueue(ChangeLanguage);

        HostScreen = new HostScreen();
        HostScreen.OnHostSignal += Host;
        HostScreen.OnBackSignal += CancelJoiningAndShowStartMenu;

        JoinScreen = new JoinScreen();
        JoinScreen.OnJoinSignal += Join;
        JoinScreen.OnBackSignal += CancelJoiningAndShowStartMenu;

        LoadGameScreen = new LoadGameScreen();
        LoadGameScreen.OnLoadSignal += Load;
        LoadGameScreen.OnBackSignal += CancelJoiningAndShowStartMenu;

        WaitingScreen = new WaitingScreen();
        WaitingScreen.OnCancelSignal += () => LeaveGame(null);

        foreach (ScreenSurface screen in Menus)
        {
            screen.IsVisible = false;
            Children.Add(screen);
        }
    }

    private ScreenSurface[] Menus => new ScreenSurface[] { StartMenuScreen, LoadGameScreen, HostScreen, JoinScreen, WaitingScreen };

    //The menus write their texts when they are created, and live as long as the application, so they are created again.
    //The screens of a game are created with it, after the language was chosen.
    private void ChangeLanguage()
    {
        if (CurrentScreen != StartMenuScreen)
            return;

        List<string> languages = GameTexts.Instance.Languages.ToList();
        string next = languages[(languages.IndexOf(GameTexts.Instance.CurrentLanguage) + 1) % languages.Count];
        GameTexts.Instance.SetLanguage(next);
        _settings.SetLanguage(next);

        foreach (ScreenSurface screen in Menus)
        {
            Children.Remove(screen);
            DisposeScreens(screen);
        }
        CreateMenus();
        Show(StartMenuScreen);
    }

    private BanList Bans => _bans ??= LoadBans();

    private BanList LoadBans()
    {
        try
        {
            return new BanList(_bansPath);
        }
        catch (Exception exception) when (exception is IOException or JsonException or UnauthorizedAccessException)
        {
            _logger.Warning($"The ban list at {_bansPath} couldn't be read, so bans are kept only until the game closes: {exception.Message}");
            return new BanList();
        }
    }

    private void Show(IScreenObject screen)
    {
        foreach (IScreenObject child in Children)
        {
            child.IsVisible = false;
        }

        screen.IsVisible = true;
        screen.IsFocused = true;
        CurrentScreen = screen;

        //The local network is searched only while the join screen shows what was found.
        if (screen == JoinScreen)
            StartFindingGames();
        else
            StopFindingGames();
    }

    private void StartFindingGames()
    {
        if (_finder is not null)
            return;

        LanGameFinder finder = new LanGameFinder(_discovery);
        try
        {
            finder.Start();
            _finder = finder;
        }
        catch (System.Net.Sockets.SocketException exception)
        {
            _logger.Warning($"Games on the local network can't be searched for: {exception.Message}");
            _closing.Add(finder.DisposeAsync().AsTask());
        }
    }

    private void StopFindingGames()
    {
        if (_finder is null)
            return;

        _closing.RemoveAll(x => x.IsCompleted);
        _closing.Add(_finder.DisposeAsync().AsTask());
        _finder = null;
        JoinScreen.SetLanGames(new List<DiscoveredGame>());
    }

    private void StartSinglePlayer()
    {
        Game = OnlineGame.CreateSinglePlayer(_logger, startingTimeMode: _startingTimeMode);
        StartJoining(Game.JoinAsync(OnlineGame.SinglePlayerName), StartMenuScreen);
        WaitingScreen.SetMessage(GameTexts.Instance.Get("menu-opening-creation"));
        Show(WaitingScreen);
    }

    private void ShowLoadGameScreen()
    {
        LoadGameScreen.SetSaves(_saves?.List() ?? new List<SaveGameInfo>());
        Show(LoadGameScreen);
    }

    //A single-player save is played alone again, waiting for the world as a new game does. Any other is hosted, through the lobby.
    private void Load(SaveGameInfo info, int port)
    {
        if (_joining is not null)
            return;

        try
        {
            SaveGame save = _saves.Load(info);
            Game = OnlineGame.CreateFromSave(save, port, Bans, _logger, _discovery, _startingTimeMode);
        }
        catch (SaveGameException exception)
        {
            _logger.Warning($"The save '{info.Name}' couldn't be loaded: {exception.Message}");
            LoadGameScreen.SetStatus(ErrorTexts.Get(exception.Error), Color.AnsiRedBright);
            return;
        }
        catch (SocketException exception)
        {
            LoadGameScreen.SetStatus(GetHostingFailureText(port, exception), Color.AnsiRedBright);
            return;
        }

        StartJoining(Game.JoinAsync(info.HostName), LoadGameScreen);
        if (Game.IsSinglePlayer)
        {
            WaitingScreen.SetMessage(GameTexts.Instance.Get("menu-loading", ("save", info.Name)));
            Show(WaitingScreen);
        }
        else
        {
            LoadGameScreen.SetStatus(GameTexts.Instance.Get("menu-starting"), Color.White);
        }
    }

    private string GetHostingFailureText(int port, SocketException exception)
    {
        _logger.Warning($"The game can't be hosted on port {port}: {exception.Message}");
        return GameTexts.Instance.Get("menu-host-failed", ("port", port), ("reason", ErrorTexts.Get(exception.SocketErrorCode)));
    }

    private void ShowHostScreen()
    {
        HostScreen.SetAllowDifferentVersions(false);
        Show(HostScreen);
    }

    private void Host(string playerName, int port, bool allowDifferentVersions)
    {
        if (_joining is not null)
            return;

        try
        {
            Game = OnlineGame.CreateHost(port, Bans, _logger, discovery: _discovery, allowDifferentVersions: allowDifferentVersions, startingTimeMode: _startingTimeMode);
        }
        catch (SocketException exception)
        {
            HostScreen.SetStatus(GetHostingFailureText(port, exception), Color.AnsiRedBright);
            return;
        }

        StartJoining(Game.JoinAsync(playerName), HostScreen);
        HostScreen.SetStatus(GameTexts.Instance.Get("menu-starting"), Color.White);
    }

    private void Join(string playerName, string address, int port)
    {
        if (_joining is not null)
            return;

        Game = OnlineGame.CreateGuest(address, port, _logger);
        StartJoining(Game.JoinAsync(playerName), JoinScreen);
        JoinScreen.SetStatus(GameTexts.Instance.Get("menu-connecting", ("address", $"{address}:{port}")), Color.White);
    }

    private void StartJoining(Task<JoinResult> joining, BaseMenuScreen from)
    {
        _joining = joining;
        _joiningFrom = from;
        _startRequested = false;
        _endedWorld = null;
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);

        //What the game's screens asked for while they were being updated, now that nothing is iterating over them.
        while (_deferred.TryDequeue(out Action action))
        {
            action();
        }

        if (_saving is not null && _saving.IsCompleted)
            FinishSaving();

        if (_finder is not null)
            JoinScreen.SetLanGames(_finder.Games);

        if (_joining is not null)
            UpdateJoining();
        else if (Game is not null && (CurrentScreen == LobbyScreen || CurrentScreen == WaitingScreen ||
                                     CurrentScreen == CreationScreen || CurrentScreen == _picker))
            UpdateWaitingForGame();
    }

    private void UpdateJoining()
    {
        if (!_joining.IsCompleted)
        {
            if (_joiningFrom == JoinScreen && Game.Client.IsAwaitingApproval)
                JoinScreen.SetStatus(GameTexts.Instance.Get("menu-waiting-approval"), Color.White);
            return;
        }

        Task<JoinResult> joining = _joining;
        _joining = null;
        JoinResult result = joining.IsCompletedSuccessfully ? joining.Result : null;
        if (result?.Joined == true)
        {
            if (!Game.IsSinglePlayer)
                ShowLobby(openCharacterStep: true);
            return;
        }

        BaseMenuScreen from = _joiningFrom;
        DisposeGame();
        //Loading a single-player save waits on its own screen; the reason goes back to the list.
        from.SetStatus(GetJoinFailureText(joining, result), Color.AnsiRedBright);
        Show(from);
    }

    private string GetJoinFailureText(Task<JoinResult> joining, JoinResult result)
    {
        if (result is null)
        {
            _logger.Warning($"Joining the game failed: {joining.Exception?.GetBaseException()}");
            return GameTexts.Instance.Get("menu-join-failed");
        }
        if (result.RejectionReason is null && result.Closure is not null)
        {
            _logger.Warning($"Connecting to the game failed ({result.Closure.Reason}): {result.Closure.Detail}");
            return GameTexts.Instance.Get("menu-connection-failed", ("reason", ErrorTexts.Get(result.Closure)));
        }
        return MenuInput.GetRejectionText(result.RejectionReason);
    }

    //In the lobby, or waiting for a single-player game: the client handles the server's messages until the world arrives.
    private void UpdateWaitingForGame()
    {
        Game.Client.Update(new EventBag());

        if (Game.Client.Disconnection is not null)
        {
            OnDisconnected(Game.Client.Disconnection);
        }
        else if (Game.Client.World is not null && Game.Client.World != _endedWorld)
        {
            StartPlaying();
        }
        else
        {
            UpdateCharacterChoice();
            UpdateLobby();
        }
    }

    private void UpdateLobby()
    {
        LobbyState lobby = Game.Client.Lobby;
        if (lobby is null || lobby.InGame)
            return;

        LobbyPlayer me = lobby.Players.FirstOrDefault(x => x.PlayerId == Game.Client.PlayerId);
        if (Game.IsSinglePlayer && CurrentScreen == WaitingScreen && !_startRequested && me is not null)
        {
            if (me.CharacterId.HasValue)
            {
                _startRequested = true;
                WaitingScreen.SetMessage(Game.LoadedSave is null ? GameTexts.Instance.Get("menu-creating-world") : GameTexts.Instance.Get("menu-loading", ("save", Game.LoadedSave.Name)));
                _ = Game.Client.StartGameAsync();
            }
            else if (lobby.CatalogSeed.HasValue)
                OpenCharacterStep();
        }
        else if (Game.IsSinglePlayer && CurrentScreen == WaitingScreen && Game.Client.CharacterChoice is { RequestId: 0, Error: { } error })
        {
            DisposeGame();
            StartMenuScreen.SetStatus(ErrorTexts.Get(error), Color.AnsiRedBright);
            Show(StartMenuScreen);
        }
        else if (CurrentScreen == LobbyScreen)
        {
            LobbyScreen.Refresh();
            if (_openCharacterStep && me is not null)
            {
                _openCharacterStep = false;
                if (lobby.RequiresCharacter && me.CharacterId is null)
                    OpenCharacterStep();
            }
        }
        else if (_picker is not null && CurrentScreen == _picker && lobby.SavedParty is not null)
            _picker.Refresh(lobby);
    }

    private void OpenCharacterStep()
    {
        LobbyState lobby = Game?.Client.Lobby;
        if (CreationScreen is not null || _picker is not null)
            return;
        if (lobby?.CatalogSeed is { } seed)
        {
            if (_draft is null || _draftSeed != seed)
            {
                _creationProperties ??= new WorldGenerator().CreateWorldProperties();
                string name = Game.IsSinglePlayer ? OnlineGame.SinglePlayerName : Game.PlayerName;
                _draft = StarterCharacters.CreateDraft(_creationProperties, seed, name);
                _draftSeed = seed;
            }
            if (lobby.Players.Any(x => x.PlayerId == Game.Client.PlayerId && x.CharacterId.HasValue))
                _ = Game.Client.EditCharacterAsync(seed);
            CreationScreen = new CharacterCreationScreen(_draft, _creationProperties.CharacterAbilities, _creationProperties.CraftingRecipes);
            CreationScreen.Submitted += build => _choiceSending = Game.Client.SubmitCharacterAsync(++_choiceId, seed, build);
            CreationScreen.Cancelled += () => _deferred.Enqueue(CancelDraft);
            Children.Add(CreationScreen);
            Show(CreationScreen);
        }
        else if (lobby?.SavedParty is not null && Game.Client.PlayerId is { } playerId)
        {
            _picker = new CharacterPickerScreen(lobby, playerId);
            _picker.Selected += characterId =>
            {
                if (_choiceSending is not null)
                    return;
                _picker.SetStatus(GameTexts.Instance.Get("menu-selecting-character"), Color.White);
                _choiceSending = Game.Client.SelectCharacterAsync(++_choiceId, characterId);
            };
            _picker.Closed += () => _deferred.Enqueue(ReturnFromCharacterStep);
            Children.Add(_picker);
            Show(_picker);
        }
    }

    private void UpdateCharacterChoice()
    {
        if (_choiceSending?.IsCompleted != true)
            return;

        CharacterChoiceResult result = Game.Client.CharacterChoice;
        bool sent = _choiceSending.IsCompletedSuccessfully && _choiceSending.Result;
        if (sent && result?.RequestId != _choiceId)
            return;

        _choiceSending = null;
        string error = null;
        if (!sent)
            error = GameTexts.Instance.Get("menu-choice-not-sent");
        else if (result.Error is { } choiceError)
            error = ErrorTexts.Get(choiceError);

        if (error is null)
            ReturnFromCharacterStep();
        else if (CreationScreen is not null)
            CreationScreen.RejectSubmission(error);
        else
            _picker?.SetStatus(error, Color.AnsiRedBright);
    }

    private void ReturnFromCharacterStep()
    {
        RemoveCharacterScreens();
        if (Game is not null)
            Show(Game.IsSinglePlayer ? WaitingScreen : LobbyScreen);
    }

    private void CancelDraft()
    {
        _draft = null;
        _draftSeed = null;
        if (Game.IsSinglePlayer)
            LeaveGame(null);
        else
            ReturnFromCharacterStep();
    }

    private void ShowLobby(bool openCharacterStep = false)
    {
        RemoveLobby();
        LobbyScreen = new LobbyScreen(Game);
        LobbyScreen.OnLeaveSignal += () => LeaveGame(null);
        LobbyScreen.OnCharacterSignal += () => _deferred.Enqueue(OpenCharacterStep);
        _openCharacterStep = openCharacterStep;
        Children.Add(LobbyScreen);
        Show(LobbyScreen);
    }

    private void StartPlaying()
    {
        RemoveCharacterScreens();
        _draft = null;
        _draftSeed = null;
        RemoveLobby();
        _endedWorld = null;
        ShowRootScreen();
    }

    private void ShowRootScreen()
    {
        var previousLog = RootScreen?.MainScreen.LogScreen;
        bool replacesScreens = RootScreen is not null;
        RemoveRootScreen();
        RootScreen = new RootScreen(Game.GetSession(), Game.Role, Game.JoinRequests, _settings);
        if (previousLog is not null)
            RootScreen.MainScreen.LogScreen.CopyHistoryFrom(previousLog);
        RootScreen.OnRestartSignal += () => _deferred.Enqueue(OnGameOverContinuing);
        RootScreen.OnLeaveSignal += () => _deferred.Enqueue(() => LeaveGame(null));
        RootScreen.OnDisconnectedSignal += closure => _deferred.Enqueue(() => OnDisconnected(closure));
        RootScreen.OnWorldReplacedSignal += () => _deferred.Enqueue(ShowRootScreen);
        RootScreen.OnSaveSignal += StartSaving;
        RootScreen.OnPauseChangedSignal += paused => _ = Game?.SetClockPausedAsync(paused);
        Children.Add(RootScreen);
        Show(RootScreen);
        RootScreen.OpenMainScreen();
        //A resync closes whatever was open, the pause menu included.
        if (replacesScreens)
        {
            RootScreen.MainScreen.IgnoreHeldKeys();
            _ = Game.SetClockPausedAsync(false);
        }
    }

    private void StartSaving(string name)
    {
        if (_saving is not null)
            return;
        if (_saves is null)
        {
            RootScreen.SaveGameScreen.SetStatus(GameTexts.Instance.Get("menu-save-impossible"), Color.AnsiRedBright);
            return;
        }

        try
        {
            _saving = Game.SaveAsync(name, _saves);
        }
        catch (SaveGameException exception)
        {
            RootScreen.SaveGameScreen.SetStatus(ErrorTexts.Get(exception.Error), Color.AnsiRedBright);
        }
    }

    private void FinishSaving()
    {
        Task<SaveGameInfo> saving = _saving;
        _saving = null;
        if (RootScreen is null)
            return;

        if (saving.IsCompletedSuccessfully)
        {
            RootScreen.SaveGameScreen.SetStatus(GameTexts.Instance.Get("menu-saved", ("save", saving.Result.Name)), Color.AnsiGreenBright);
            return;
        }

        Exception error = saving.Exception?.GetBaseException();
        if (error is not SaveGameException { Error: SaveGameError.NameInUse })
            _logger.Error($"Saving the game failed: {error}");
        RootScreen.SaveGameScreen.SetStatus(ErrorTexts.Get(error is SaveGameException saveError ? saveError.Error : SaveGameError.NotWritable), Color.AnsiRedBright);
    }

    //The multiplayer connection stays open for the next lobby. A local game returns to the main menu.
    private void OnGameOverContinuing()
    {
        if (Game is null)
            return;

        _endedWorld = Game.Session?.World;
        Game.EndSession();
        RemoveRootScreen();
        if (Game.IsSinglePlayer)
            LeaveGame(null);
        else
        {
            ShowLobby();
        }
    }

    private void OnDisconnected(ConnectionClosure closure)
    {
        _logger.Warning($"The connection with the game was lost ({closure.Reason}): {closure.Detail}");
        LeaveGame(GameTexts.Instance.Get("menu-connection-lost", ("reason", ErrorTexts.Get(closure))));
    }

    /// <summary>
    /// Leaves the game (for the host, ending it for everyone) and goes back to the start menu, with a message if there is one.
    /// </summary>
    private void LeaveGame(string message)
    {
        _joining = null;
        DisposeGame();
        StartMenuScreen.SetStatus(message ?? string.Empty, Color.AnsiRedBright);
        Show(StartMenuScreen);
    }

    private void CancelJoiningAndShowStartMenu()
    {
        if (_joining is not null)
        {
            _joining = null;
            DisposeGame();
        }
        HostScreen.SetStatus(string.Empty, Color.White);
        JoinScreen.SetStatus(string.Empty, Color.White);
        LoadGameScreen.SetStatus(string.Empty, Color.White);
        Show(StartMenuScreen);
    }

    private void DisposeGame()
    {
        RemoveCharacterScreens();
        _draft = null;
        _draftSeed = null;
        RemoveRootScreen();
        RemoveLobby();
        if (Game is null)
            return;

        OnlineGame game = Game;
        Game = null;
        _closing.RemoveAll(x => x.IsCompleted);
        _closing.Add(LeaveQuietlyAsync(game));
    }

    private async Task LeaveQuietlyAsync(OnlineGame game)
    {
        try
        {
            await game.LeaveAsync();
        }
        catch (Exception exception)
        {
            _logger.Warning($"Leaving the game failed: {exception.Message}");
        }
    }

    private void RemoveRootScreen()
    {
        if (RootScreen is null)
            return;

        RootScreen.DetachFromSession();
        Children.Remove(RootScreen);
        DisposeScreens(RootScreen);
        RootScreen = null;
    }

    private void RemoveLobby()
    {
        if (LobbyScreen is null)
            return;

        Children.Remove(LobbyScreen);
        DisposeScreens(LobbyScreen);
        LobbyScreen = null;
    }

    private void RemoveCharacterScreens()
    {
        _choiceSending = null;
        foreach (IScreenObject screen in new IScreenObject[] { CreationScreen, _picker })
        {
            if (screen is null)
                continue;
            Children.Remove(screen);
            DisposeScreens(screen);
        }
        CreationScreen = null;
        _picker = null;
    }

    //Surfaces hold the textures they are drawn on. Released here, on the game's thread, rather than by the garbage collector's
    //finalizers on another one.
    private static void DisposeScreens(IScreenObject screen)
    {
        foreach (IScreenObject child in screen.Children.ToList())
        {
            DisposeScreens(child);
        }
        (screen as IDisposable)?.Dispose();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        return CurrentScreen?.ProcessKeyboard(keyboard) ?? false;
    }

    /// <summary>
    /// Leaves the game, if any, and waits for every game left to finish closing, so the others are told.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        //A save being written is finished first: the server it reads from is about to stop.
        if (_saving is not null)
            await Task.WhenAny(_saving);
        DisposeGame();
        StopFindingGames();
        await Task.WhenAll(_closing);
        GC.SuppressFinalize(this);
    }
}
