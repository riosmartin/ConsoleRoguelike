using ConsoleRoguelike.Application.EventPresentation;
using ConsoleRoguelike.Application.Screens.Inventories;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Engine;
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
    public MarginContainer InventoryContainer { get; private set; }
    public ScreenSurface ActiveScreen { get; private set; }
    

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
        InventoryContainer = new MarginContainer("", InventoryScreen);
        InventoryContainer.Position = new Point(0, 0);
        InventoryContainer.IsVisible = false;
        InventoryScreen.OnCloseSignal += OnInventoryClosing;

        /*
        LootScreen = new LootScreen(GameState);
        LootContainer = new MarginContainer("", LootScreen);
        InventoryContainer.Position = new Point(0, 0);
        InventoryContainer.IsVisible = false;
        InventoryScreen.OnCloseSignal += OnInventoryClosing;*/

        
        Children.Add(InventoryContainer);
        Children.Add(MainScreen);

        OpenMainScreen();
    }

    private void OnInventoryClosing()
    {
        OpenMainScreen();
    }
 
    public void OpenMainScreen()
    {
        InventoryContainer.IsVisible = false;
        MainScreen.IsFocused = true;
        MainScreen.IsVisible = true;
        ActiveScreen = MainScreen;
    }

    public void OpenInventory()
    {
        InventoryScreen.SetOwner(GameState.Hero);
        InventoryContainer.IsVisible = true;
        InventoryScreen.IsFocused = true;
        MainScreen.IsVisible = false;
        ActiveScreen = InventoryScreen;
    }

    public void OpenLootScreen(Point tilePosition)
    {
        InventoryContainer.IsVisible = false;
        MainScreen.IsVisible = false;
        ActiveScreen = LootScreen;
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        base.ProcessKeyboard(keyboard);
        return ActiveScreen.ProcessKeyboard(keyboard);
    }
}