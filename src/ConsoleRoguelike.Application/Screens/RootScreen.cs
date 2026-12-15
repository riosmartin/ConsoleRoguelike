using ConsoleRoguelike.Application.EventPresentation;
using ConsoleRoguelike.Application.Screens.Banking;
using ConsoleRoguelike.Application.Screens.GameOver;
using ConsoleRoguelike.Application.Screens.Inventories;
using ConsoleRoguelike.Application.Screens.Inventories.ItemTarget.Abilities;
using ConsoleRoguelike.Application.Screens.Inventories.ItemTarget.Items;
using ConsoleRoguelike.Application.Screens.Looting;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Screens.MapBoards;
using ConsoleRoguelike.Application.Screens.Menus;
using ConsoleRoguelike.Application.Screens.Skills;
using ConsoleRoguelike.Application.Screens.Stealing;
using ConsoleRoguelike.Application.Screens.Trading;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.Demo.Inhabitants.MapBoards;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Trades;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Multiplayer.Server;
using ConsoleRoguelike.Networking.Connections;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens;

public class RootScreen : ScreenObject
{
    public static readonly Point ScreenSize = new Point(160, 45);

    public delegate void OnRestartSignalEvent();
    public delegate void OnLeaveSignalEvent();
    public delegate void OnDisconnectedSignalEvent(ConnectionClosure closure);
    public delegate void OnWorldReplacedSignalEvent();
    public delegate void OnSaveSignalEvent(string name);

    /// <summary>
    /// Raised when the player wants a new game after the game over: a restart in single player, the lobby otherwise.
    /// </summary>
    public event OnRestartSignalEvent OnRestartSignal;

    /// <summary>
    /// Raised when the player leaves the game from the pause menu.
    /// </summary>
    public event OnLeaveSignalEvent OnLeaveSignal;

    /// <summary>
    /// Raised when the connection with the game is lost.
    /// </summary>
    public event OnDisconnectedSignalEvent OnDisconnectedSignal;

    /// <summary>
    /// Raised when the session's world was replaced: these screens show the old one, so new ones have to be created.
    /// </summary>
    public event OnWorldReplacedSignalEvent OnWorldReplacedSignal;

    /// <summary>
    /// Raised when the player names a save. Whoever owns the server writes it, and tells <see cref="SaveGameScreen"/> how it went.
    /// </summary>
    public event OnSaveSignalEvent OnSaveSignal;

    public PlayerRole Role { get; }

    public World World { get; set; }
    public GameSession Session { get; set; }
    public EventPresentationEngine EventPresentationEngine { get; set; }
    public MainScreen MainScreen { get; set; }
    public InventoryScreen InventoryScreen { get; set; }
    public LootScreen LootScreen { get; set; }
    public StealingScreen StealingScreen { get; set; }  
    public BuyScreen BuyScreen { get; set; }
    public SellScreen SellScreen { get; set; }
    public DepositScreen DepositScreen { get; set; }
    public WithdrawScreen WithdrawScreen { get; set; }
    public GoldAmountScreen GoldAmountScreen { get; set; }
    public MapBoardScreen MapBoardScreen { get; set; }
    public SkillsScreen SkillsScreen { get; set; }
    public InventoryItemTargetScreen InventoryItemTargetScreen { get; set; }
    public InventoryAbilityItemTargetScreen InventoryAbilityItemTargetScreen { get; set; }
    public GameOverScreen GameOverScreen { get; set; }
    public PauseMenuScreen PauseMenuScreen { get; set; }
    public SaveGameScreen SaveGameScreen { get; set; }

    /// <summary>
    /// The host's panel with the players asking to join. Null for everyone else.
    /// </summary>
    public JoinRequestsScreen JoinRequestsScreen { get; }
    public TopLevelScreen ActiveScreen { get; private set; }

    private List<TopLevelScreen> Screens = new List<TopLevelScreen>();
    public RootScreen(GameSession session, PlayerRole role = PlayerRole.SinglePlayer, HostJoinRequests joinRequests = null)
    {
        UseMouse = true;
        Session = session;
        Role = role;
        World = session.World;
        EventPresentationEngine = new EventPresentationEngine(this);

        MainScreen = new MainScreen(World, this);
        MainScreen.Position = new Point(0, 0);

        Session.OnInvalidActionResult += MainScreen.PresentInvalidActionResult;
        Session.OnActionRefused += OnSessionActionRefused;
        Session.OnPlayerConnectionChanged += OnSessionPlayerConnectionChanged;
        Session.OnDisconnected += OnSessionDisconnected;
        Session.OnWorldReplaced += OnSessionWorldReplaced;

        InventoryScreen = new InventoryScreen(World, Session);
        InventoryScreen.Position = new Point(0, 0);
        InventoryScreen.IsVisible = false;
        InventoryScreen.OnCloseSignal += OnInventoryClosing;
        InventoryScreen.OnUseItemOnTileSignal += OnUseItemOnTile;

        LootScreen = new LootScreen(World, Session);
        LootScreen.Position = new Point(0, 0);
        LootScreen.IsVisible = false;
        LootScreen.OnCloseSignal += OnLootScreenClosing;

        StealingScreen = new StealingScreen(World, Session);
        StealingScreen.Position = new Point(0, 0);
        StealingScreen.IsVisible = false;
        StealingScreen.OnCloseSignal += OnStealingScreenClosing;

        BuyScreen = new BuyScreen(World, this);
        BuyScreen.Position = new Point(0, 0);
        BuyScreen.IsVisible = false;
        BuyScreen.OnCloseSignal += OnShopScreenClosing;

        SellScreen = new SellScreen(World, this);
        SellScreen.Position = new Point(0, 0);
        SellScreen.IsVisible = false;
        SellScreen.OnCloseSignal += OnShopScreenClosing;

        DepositScreen = new DepositScreen(World, this);
        DepositScreen.Position = new Point(0, 0);
        DepositScreen.IsVisible = false;
        DepositScreen.OnCloseSignal += OnStashScreenClosing;
        DepositScreen.OnSwitchSignal += () => OpenWithdrawScreen(DepositScreen.Vault);
        DepositScreen.OnGoldSignal += () => OpenGoldAmountScreen(DepositScreen);

        WithdrawScreen = new WithdrawScreen(World, this);
        WithdrawScreen.Position = new Point(0, 0);
        WithdrawScreen.IsVisible = false;
        WithdrawScreen.OnCloseSignal += OnStashScreenClosing;
        WithdrawScreen.OnSwitchSignal += () => OpenDepositScreen(WithdrawScreen.Vault);
        WithdrawScreen.OnGoldSignal += () => OpenGoldAmountScreen(WithdrawScreen);

        GoldAmountScreen = new GoldAmountScreen();
        GoldAmountScreen.IsVisible = false;
        GoldAmountScreen.OnConfirmSignal += OnGoldAmountConfirmed;
        GoldAmountScreen.OnBackSignal += OnGoldAmountScreenClosing;

        MapBoardScreen = new MapBoardScreen();
        MapBoardScreen.Position = new Point(0, 0);
        MapBoardScreen.IsVisible = false;
        MapBoardScreen.OnCloseSignal += OnMapBoardScreenClosing;

        SkillsScreen = new SkillsScreen(World, Session.Hero);
        SkillsScreen.Position = new Point(0, 0);
        SkillsScreen.IsVisible = false;
        SkillsScreen.OnCloseSignal += OnSkillsScreenClosing;
        SkillsScreen.OnTileTargetAbilityCast += OnTileTargetAbilityCastSelected;
        SkillsScreen.OnSelfTargetAbilityCast += OnSelfTargetAbilityCastSelected;
        SkillsScreen.OnItemTargetAbilityCast += OnItemTargetAbilityCastSelected;
        InventoryItemTargetScreen = new InventoryItemTargetScreen(World, Session.Hero);
        InventoryItemTargetScreen.Position = new Point(0, 0);
        InventoryItemTargetScreen.IsVisible = false;
        InventoryItemTargetScreen.OnCloseSignal += OnInventoryItemTargetScreenClosing;
        InventoryItemTargetScreen.OnUseOnItemSignal += OnInventoryItemTargetScreenUsingItem;

        InventoryAbilityItemTargetScreen = new InventoryAbilityItemTargetScreen(World, Session.Hero);
        InventoryAbilityItemTargetScreen.Position = new Point(0, 0);
        InventoryAbilityItemTargetScreen.IsVisible = false;
        InventoryAbilityItemTargetScreen.OnCloseSignal += OnInventoryAbilityTargetScreenClosing;
        InventoryAbilityItemTargetScreen.OnCastOnItemSignal += OnInventoryAbilityTargetScreenCasting;

        GameOverScreen = new GameOverScreen(role != PlayerRole.SinglePlayer);
        GameOverScreen.Position = new Point(0, 0);
        GameOverScreen.IsVisible = false;
        GameOverScreen.OnRestartSignal += OnGameOverScreenRestarting;

        PauseMenuScreen = new PauseMenuScreen(role);
        PauseMenuScreen.IsVisible = false;
        PauseMenuScreen.OnResumeSignal += OpenMainScreen;
        PauseMenuScreen.OnLeaveSignal += OnPauseMenuLeaving;
        PauseMenuScreen.OnSaveSignal += OpenSaveGameScreen;

        SaveGameScreen = new SaveGameScreen();
        SaveGameScreen.IsVisible = false;
        SaveGameScreen.OnSaveSignal += OnSaveGameScreenSaving;
        SaveGameScreen.OnBackSignal += OpenPauseMenu;


        Screens.Add(MainScreen);
        Screens.Add(InventoryScreen);
        Screens.Add(LootScreen);
        Screens.Add(StealingScreen);
        Screens.Add(BuyScreen);
        Screens.Add(SellScreen);
        Screens.Add(DepositScreen);
        Screens.Add(WithdrawScreen);
        Screens.Add(GoldAmountScreen);
        Screens.Add(MapBoardScreen);
        Screens.Add(SkillsScreen);
        Screens.Add(InventoryItemTargetScreen);
        Screens.Add(InventoryAbilityItemTargetScreen);
        Screens.Add(GameOverScreen);
        Screens.Add(PauseMenuScreen);
        Screens.Add(SaveGameScreen);

        foreach (ScreenSurface screen in Screens)
        {
            Children.Add(screen);
        }

        if (joinRequests is not null)
        {
            //In the top right corner of the map, over it, only while someone is asking.
            JoinRequestsScreen = new JoinRequestsScreen(joinRequests);
            JoinRequestsScreen.Position = new Point(MainScreen.MapScreen.Width - JoinRequestsScreen.Width + 1, 2);
            JoinRequestsScreen.IsVisible = false;
            Children.Add(JoinRequestsScreen);
        }

        OpenMainScreen();
    }

    private void CloseAllScreens()
    {
        foreach (ScreenSurface screen in Screens)
        {
            screen.IsVisible = false;
            screen.IsFocused = false;
        }
    }

    private void OnInventoryClosing()
    {
        OpenMainScreen();
    }

    private void OnLootScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnStealingScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnShopScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnStashScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnGoldAmountScreenClosing()
    {
        SetActiveScreen(GoldAmountScreen.StashScreen);
    }

    private void OnGoldAmountConfirmed(int amount)
    {
        if (EventPresentationEngine.IsPresenting)
            return;

        BaseStashScreen stashScreen = GoldAmountScreen.StashScreen;
        SetActiveScreen(stashScreen);
        stashScreen.MoveGold(amount);
    }

    private void OnMapBoardScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnSkillsScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnInventoryItemTargetScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnInventoryAbilityTargetScreenClosing()
    {
        OpenMainScreen();
    }

    private void OnGameOverScreenRestarting()
    {
        OnRestartSignal?.Invoke();
    }

    private void OnPauseMenuLeaving()
    {
        OnLeaveSignal?.Invoke();
    }

    private void OnSaveGameScreenSaving(string name)
    {
        SaveGameScreen.SetStatus(GameTexts.Instance.Get("menu-saving"), Color.White);
        OnSaveSignal?.Invoke(name);
    }

    private void OnSessionActionRefused()
    {
        MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-not-your-turn"));
    }

    private void OnSessionPlayerConnectionChanged(PlayerCharacter player, bool connected)
    {
        MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get(connected ? "log-player-back" : "log-player-left", ("player", player.Name)));
        MainScreen.UpdateUI();
    }

    private void OnSessionDisconnected(ConnectionClosure closure)
    {
        OnDisconnectedSignal?.Invoke(closure);
    }

    private void OnSessionWorldReplaced()
    {
        OnWorldReplacedSignal?.Invoke();
    }

    /// <summary>
    /// Stops listening to the session, when other screens take over or the game ends.
    /// </summary>
    public void DetachFromSession()
    {
        Session.OnInvalidActionResult -= MainScreen.PresentInvalidActionResult;
        Session.OnActionRefused -= OnSessionActionRefused;
        Session.OnPlayerConnectionChanged -= OnSessionPlayerConnectionChanged;
        Session.OnDisconnected -= OnSessionDisconnected;
        Session.OnWorldReplaced -= OnSessionWorldReplaced;
    }

    /// <summary>
    /// After the world changed, closes the open screen if what it shows is gone: a pile someone else took or left in another map,
    /// a trader or a target that left the map, or anything at all when the hero died. A shop also closes when its trader stops
    /// serving the hero, as when someone of the party commits a crime, and so does the stash. Otherwise the screen lists the items that
    /// there are now, and targeting with an item that is gone is cancelled.
    /// Others play outside this player's turn, so this can happen any time.
    /// </summary>
    public void OnWorldUpdated()
    {
        MainScreen.State.OnWorldUpdated();

        if (ActiveScreen == MainScreen || ActiveScreen == GameOverScreen || ActiveScreen == PauseMenuScreen || ActiveScreen == SaveGameScreen)
            return;

        bool subjectGone = !World.CurrentMap.InhabitantExists(Session.Hero)
                           || (ActiveScreen == LootScreen && (LootScreen.Map != World.CurrentMap || World.CurrentMap.GetItemContainerAt(LootScreen.TilePosition) is null))
                           || (ActiveScreen == BuyScreen && !World.CurrentMap.InhabitantExists(BuyScreen.Seller))
                           || (ActiveScreen == SellScreen && !World.CurrentMap.InhabitantExists(SellScreen.Buyer))
                           || (ActiveScreen == StealingScreen && !World.CurrentMap.InhabitantExists(StealingScreen.Target))
                           || (ActiveScreen == MapBoardScreen && !World.CurrentMap.InhabitantExists(MapBoardScreen.MapBoard));
        BaseStashScreen stashScreen = ActiveScreen == GoldAmountScreen ? GoldAmountScreen.StashScreen : ActiveScreen as BaseStashScreen;
        subjectGone |= stashScreen is not null && !World.CurrentMap.InhabitantExists(stashScreen.Vault);
        Trader trader = ActiveScreen == BuyScreen ? BuyScreen.Seller : ActiveScreen == SellScreen ? SellScreen.Buyer : null;
        if (subjectGone)
            OpenMainScreen();
        else if (trader is not null && trader.RefusesService(Session.Hero, World))
        {
            OpenMainScreen();
            PrintTradeRefused(trader);
        }
        else if (stashScreen is not null && Lindernix.IsWanted(Session.Hero, World))
        {
            OpenMainScreen();
            PrintStashRefused(stashScreen.Vault);
        }
        else if (stashScreen is not null)
            stashScreen.RefreshItems();
        else if (ActiveScreen == BuyScreen)
            BuyScreen.RefreshStock();
        else if (ActiveScreen == SellScreen)
            SellScreen.RefreshStock();
        else if (ActiveScreen == InventoryScreen)
            InventoryScreen.RefreshItems();
        else if (ActiveScreen == LootScreen)
            LootScreen.RefreshItems();
        else if (ActiveScreen == StealingScreen)
            StealingScreen.RefreshItems();
        else if (ActiveScreen == InventoryAbilityItemTargetScreen)
            InventoryAbilityItemTargetScreen.RefreshItems();
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);
        if (JoinRequestsScreen is not null)
        {
            JoinRequestsScreen.UpdateView();
            JoinRequestsScreen.IsVisible = JoinRequestsScreen.HasRequests && ActiveScreen == MainScreen;
        }
    }

    private void OnTileTargetAbilityCastSelected(TileTargetAbility ability)
    {
        MainScreen.SetState(new TileTargetAbilityState(MainScreen, World, this, ability));
        SetActiveScreen(MainScreen);
    }

    private void OnSelfTargetAbilityCastSelected(SelfTargetAbility ability)
    {
        Session.SubmitAction(new CastSelfTargetAbilityAction(ability));
        SetActiveScreen(MainScreen);
    }

    private void OnItemTargetAbilityCastSelected(ItemTargetAbility ability)
    {
        InventoryAbilityItemTargetScreen.SetOwner(Session.Hero, ability);
        SetActiveScreen(InventoryAbilityItemTargetScreen);
    }
    
    private void OnUseItemOnTile(UsableOnTileItem item)
    {
        MainScreen.SetState(new TileTargetItemState(MainScreen, World, this, item));
        SetActiveScreen(MainScreen);
    }

    private void OnInventoryItemTargetScreenUsingItem(Item targetItem, UsableOnItemItem item)
    {
        Session.SubmitAction(new UseItemOnItemAction(item, targetItem));
        SetActiveScreen(MainScreen);
    }

    private void OnInventoryAbilityTargetScreenCasting(Item targetItem, ItemTargetAbility ability)
    {
        Session.SubmitAction(new CastItemTargetAbilityAction(ability, targetItem));
        SetActiveScreen(MainScreen);
    }

    
    public void SetActiveScreen(TopLevelScreen screen)
    {
        CloseAllScreens();
        screen.IsVisible = true;
        screen.IsFocused = true;
        ActiveScreen = screen;
    }

    public void OpenMainScreen()
    {
        SetActiveScreen(MainScreen);
    }

    public void OpenInventory()
    {
        InventoryScreen.SetOwner(Session.Hero);
        SetActiveScreen(InventoryScreen);
    }

    public void OpenLootScreen(Point tilePosition)
    {
        LootScreen.SetTilePosition(tilePosition);
        SetActiveScreen(LootScreen);
    }

    public void OpenBuyScreen(Trader seller)
    {
        if (seller.RefusesService(Session.Hero, World))
        {
            PrintTradeRefused(seller);
            return;
        }

        BuyScreen.SetSeller(seller);
        SetActiveScreen(BuyScreen);
    }

    public void OpenSellScreen(Trader buyer)
    {
        SellScreen.SetBuyer(buyer);
        SetActiveScreen(SellScreen);
    }

    /// <summary>
    /// Opens the stash of the vault of the map, for the banker's choice.
    /// </summary>
    public void OpenStash(Banker banker)
    {
        if (banker.RefusesService(Session.Hero, World))
        {
            PrintTradeRefused(banker);
            return;
        }

        BankVault vault = FindOnMap<BankVault>();
        if (vault is not null)
            OpenDepositScreen(vault);
    }

    /// <summary>
    /// Opens the stash from the vault itself, which only works without a banker to ask, and never for who is wanted.
    /// </summary>
    public void OpenVault(BankVault vault)
    {
        if (FindOnMap<Banker>() is not null || Lindernix.IsWanted(Session.Hero, World))
        {
            PrintInTheWay(vault);
            return;
        }

        OpenDepositScreen(vault);
    }

    public void OpenDepositScreen(BankVault vault)
    {
        DepositScreen.SetVault(vault);
        SetActiveScreen(DepositScreen);
    }

    public void OpenWithdrawScreen(BankVault vault)
    {
        WithdrawScreen.SetVault(vault);
        SetActiveScreen(WithdrawScreen);
    }

    /// <summary>
    /// Opens the field for an amount of gold over the stash, which stays visible behind it.
    /// </summary>
    public void OpenGoldAmountScreen(BaseStashScreen stashScreen)
    {
        GoldAmountScreen.SetStashScreen(stashScreen);
        SetActiveScreen(GoldAmountScreen);
        stashScreen.IsVisible = true;
    }

    public void OpenMapBoardScreen(MapBoard mapBoard)
    {
        MapBoardScreen.SetMapBoard(mapBoard, World.CurrentMap);
        SetActiveScreen(MapBoardScreen);
    }

    private T FindOnMap<T>() where T : class
    {
        return World.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<T>().FirstOrDefault();
    }

    private void PrintStashRefused(BankVault vault)
    {
        if (FindOnMap<Banker>() is Banker banker)
            PrintTradeRefused(banker);
        else
            PrintInTheWay(vault);
    }

    private void PrintInTheWay(TileInhabitant inhabitant)
    {
        MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-character-in-the-way", ("character", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(inhabitant))));
    }

    public void PrintTradeRefused(Trader trader)
    {
        MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-trade-refused", ("character", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(trader))));
    }

    public void PrintTalkRefused(Character character)
    {
        MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-talk-refused", ("character", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(character))));
    }

    public void OpenSkillsScreen()
    {
        SkillsScreen.SetAbilities(World.Properties.CharacterAbilities);
        SetActiveScreen(SkillsScreen);
    }

    public void OpenGameOverScreen()
    {
        SetActiveScreen(GameOverScreen);
    }

    /// <summary>
    /// Opens the pause menu over the map, which stays visible behind it.
    /// </summary>
    public void OpenPauseMenu()
    {
        PauseMenuScreen.Reset();
        SetActiveScreen(PauseMenuScreen);
        MainScreen.IsVisible = true;
    }

    /// <summary>
    /// Opens the screen to name a new save over the map, from the pause menu.
    /// </summary>
    public void OpenSaveGameScreen()
    {
        SaveGameScreen.Reset();
        SetActiveScreen(SaveGameScreen);
        MainScreen.IsVisible = true;
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        base.ProcessKeyboard(keyboard);
        return ActiveScreen.ProcessKeyboard(keyboard);
    }
}