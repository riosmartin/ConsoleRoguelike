using ConsoleRoguelike.Application.Commands;
using ConsoleRoguelike.Application.EventPresentation;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.GameRules.Events;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens;

public class RootScreen : ScreenObject
{
    public static readonly Point ScreenSize = new Point(160, 45);
    private static readonly Point MapSize = new Point(ScreenSize.X - 37, 33);
    private static readonly Point InventorySize = new Point(ScreenSize.X - 37, 33);
    private static readonly Point PlayerInfoSize = new Point(24, 27);
    private static readonly Point TargetSize = new Point(24, 12);

    public GameEngine Engine { get; private set; }
    public EventPresentationEngine EventPresentationEngine { get; private set; }
    public MapScreen MapScreen { get; private set; }
    public PlayerInfoScreen PlayerInfoScreen { get; private set; }
    public LogScreen LogScreen { get; private set; }
    public TargetScreen TargetScreen { get; private set; }
    public InventoryScreen InventoryScreen { get; private set; }
    public MarginContainer InventoryContainer { get; private set; }
    public MarginContainer MapContainer { get; private set; }
    public GameState GameState { get; private set; }

    public RootScreen(GameState gameState)
    {
        UseMouse = true;
        GameState = gameState;
        EventPresentationEngine = new EventPresentationEngine(this);

        Engine = new GameEngine(GameState);
        Engine.OnInvalidActionResult += PresentInvalidActionResult;

        ScreenSurface mainSurface = new ScreenSurface(ScreenSize.X - 4, ScreenSize.Y - 2);
        mainSurface.UseMouse = true;
        MarginContainer mainContainer = new MarginContainer("", mainSurface);

        MapScreen = new MapScreen(gameState.CurrentMap, MapSize.X, MapSize.Y);
        MapScreen.OnTileMouseOver += OnTileMouseOver;
        MapContainer = new MarginContainer("MAP", MapScreen);
        MapContainer.Position = new Point(0, 0);

        PlayerInfoScreen = new PlayerInfoScreen(PlayerInfoSize.X, PlayerInfoSize.Y, GameState.Hero);
        //PlayerInfoScreen = new PlayerInfoScreen(PlayerInfoSize.X, PlayerInfoSize.Y, GameState.CurrentMap.Inhabitants.Where(x => x.Object is Character).Select(x => x.Object as Character).Single(x =>  x.Name == "Julius"));
        MarginContainer playerInfoContainer = new MarginContainer("PLAYER", PlayerInfoScreen);
        playerInfoContainer.Position = new(MapContainer.Position.X + MapContainer.Width + 1, 0);

        LogScreen = new LogScreen(MapContainer.Width - 4, 6);
        MarginContainer logContainer = new MarginContainer("LOGS", LogScreen);
        logContainer.Position = new(0, MapContainer.Position.Y + MapContainer.Height);

        TargetScreen = new TargetScreen(TargetSize.X, TargetSize.Y, GameState.CurrentMap);
        MarginContainer targetContainer = new MarginContainer("TARGET", TargetScreen);
        targetContainer.Position = new(logContainer.Position.X + logContainer.Width + 1, playerInfoContainer.Position.Y + playerInfoContainer.Height);

        InventoryScreen = new InventoryScreen(InventorySize.X, InventorySize.Y);
        InventoryContainer = new MarginContainer("INVENTORY", InventoryScreen);
        InventoryContainer.Position = new Point(0, 0);
        InventoryContainer.IsVisible = false;
        InventoryScreen.OnCloseSignal += OnInventoryClosing;

        mainSurface.Children.Add(MapContainer);
        mainSurface.Children.Add(InventoryContainer);
        mainSurface.Children.Add(playerInfoContainer);
        mainSurface.Children.Add(logContainer);
        mainSurface.Children.Add(targetContainer);

        Children.Add(mainContainer);
    }

    private void OnInventoryClosing()
    {
        CloseInventory();
    }

    public void PresentInvalidActionResult(CharacterAction action, ActionResult result)
    {
        LogScreen.PrintMessage($"{action.GetType().Name} failed with result {result.GetType().Name}");
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);
        if (!EventPresentationEngine.IsPresenting)
        {
            EventBag eventBag = new EventBag();
            Engine.Next(eventBag);
            if (eventBag.HasEvents())
                EventPresentationEngine.AddEvents(eventBag);
            UpdateUI(delta);
        }

        EventPresentationEngine.Update(delta, GameState.CurrentMap.InhabitantExists(GameState.Hero));
    }

    private void UpdateUI(TimeSpan delta)
    {
        PlayerInfoScreen.UpdateView();
        MapScreen.UpdateView();
        LogScreen.Update(delta);
    }

    public void OnTileMouseOver(Point tilePosition)
    {
        TargetScreen.SetTarget(tilePosition);
    }

    private void CloseInventory()
    {
        InventoryContainer.IsVisible = false;
        MapContainer.IsVisible = !MapContainer.IsVisible;
        IsFocused = true;
    }

    private void OpenInventory()
    {
        InventoryScreen.LoadItems(GameState.Hero.Inventory.GetItems(x => true));
        InventoryContainer.IsVisible = true;
        InventoryScreen.IsFocused = true;
        MapContainer.IsVisible = !MapContainer.IsVisible;
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        /*
        if (InventoryScreen.IsVisible) //Let the InventoryScreen handle input.
            return false;
        */

        Command command = null;

        if (GameState.TurnQueue.Current.Id != GameState.Hero.Id)
            return false;

        if (keyboard.IsKeyPressed(Keys.W))
        {
            command = new MoveCommand(new Point(0, -1));
        }
        else if (keyboard.IsKeyPressed(Keys.S))
        {
            command = new MoveCommand(new Point(0, 1));
        }
        else if (keyboard.IsKeyPressed(Keys.A))
        {
            command = new MoveCommand(new Point(-1, 0));
        }
        else if (keyboard.IsKeyPressed(Keys.D))
        {
            command = new MoveCommand(new Point(1, 0));
        }
        else if (keyboard.IsKeyPressed(Keys.Space))
        {
            command = new PassCommand();
        }
        else if (keyboard.IsKeyPressed(Keys.I))
        {
            OpenInventory();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.Escape))
        {
            Game.Instance.MonoGameInstance.Exit();
        }

        if (command is not null)
        {
            GameState.Hero.SetNextAction(command.GetAction(GameState.Hero, GameState));
            return true;
        }

        return false;
    }
}