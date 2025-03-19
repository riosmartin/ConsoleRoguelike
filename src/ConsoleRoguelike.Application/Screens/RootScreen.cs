using ConsoleRoguelike.Application.EventPresentation;
using ConsoleRoguelike.Application.Screens.Inventories;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens;

public class RootScreen : ScreenObject
{
    public static readonly Point ScreenSize = new Point(160, 45);
    
    public GameState GameState { get; private set; }
    public GameEngine Engine { get; private set; }
    public EventPresentationEngine EventPresentationEngine { get; private set; }
    public MainScreen MainScreen { get; private set; }
    public InventoryScreen InventoryScreen { get; private set; }
    public LootScreen LootScreen { get; private set; }
    public BuyScreen BuyScreen { get; private set; }
    public SellScreen SellScreen { get; private set; }
    
    public TopLevelScreen ActiveScreen { get; private set; }

    private List<TopLevelScreen> Screens = new List<TopLevelScreen>();
    public RootScreen(GameState gameState)
    {
        UseMouse = true;
        GameState = gameState;
        EventPresentationEngine = new EventPresentationEngine(this);
        Engine = new GameEngine(GameState);

        MainScreen = new MainScreen(GameState, this);
        MainScreen.Position = new Point(0, 0);

        Engine.OnInvalidActionResult += MainScreen.PresentInvalidActionResult;

        InventoryScreen = new InventoryScreen(GameState);
        InventoryScreen.Position = new Point(0, 0);
        InventoryScreen.IsVisible = false;
        InventoryScreen.OnCloseSignal += OnInventoryClosing;

        
        LootScreen = new LootScreen(GameState);
        LootScreen.Position = new Point(0, 0);
        LootScreen.IsVisible = false;
        LootScreen.OnCloseSignal += OnLootScreenClosing;

        BuyScreen = new BuyScreen(GameState, this);
        BuyScreen.Position = new Point(0, 0);
        BuyScreen.IsVisible = false;
        BuyScreen.OnCloseSignal += OnShopScreenClosing;

        SellScreen = new SellScreen(GameState, this);
        SellScreen.Position = new Point(0, 0);
        SellScreen.IsVisible = false;
        SellScreen.OnCloseSignal += OnShopScreenClosing;

        Screens.Add(MainScreen);
        Screens.Add(InventoryScreen);
        Screens.Add(LootScreen);
        Screens.Add(BuyScreen);
        Screens.Add(SellScreen);


        foreach (ScreenSurface screen in Screens)
        {
            Children.Add(screen);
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

    private void OnShopScreenClosing()
    {
        OpenMainScreen();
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
        InventoryScreen.SetOwner(GameState.Hero);
        SetActiveScreen(InventoryScreen);
    }

    public void OpenLootScreen(Point tilePosition)
    {
        LootScreen.SetTilePosition(tilePosition);
        SetActiveScreen(LootScreen);
    }

    public void OpenBuyScreen(TradeStand tradeStand)
    {
        BuyScreen.SetTradeStand(tradeStand);
        SetActiveScreen(BuyScreen);
    }

    public void OpenSellScreen(TradeStand tradeStand)
    {
        SellScreen.SetTradeStand(tradeStand);
        SetActiveScreen(SellScreen);
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        base.ProcessKeyboard(keyboard);
        return ActiveScreen.ProcessKeyboard(keyboard);
    }
}