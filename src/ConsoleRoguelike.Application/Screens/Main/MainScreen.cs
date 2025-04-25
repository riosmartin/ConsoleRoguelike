using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main;

public class MainScreen : MarginContainer, TopLevelScreen
{
    private static readonly Point MapSize = new Point(RootScreen.ScreenSize.X - 37, 33);
    private static readonly Point InhabitantInfoSize = new Point(26, MapSize.Y + 2);
    public World World { get; private set; }
    public RootScreen RootScreen { get; private set; }
    public MapScreen MapScreen { get; private set; }
    public InhabitantInfoScreen InhabitantInfoScreen { get; private set; }
    public LogScreen LogScreen { get; private set; }
    public MainScreenState State { get; private set; }

    public MainScreen(World world,
                      RootScreen rootScreen) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        World = world;
        RootScreen = rootScreen;
        UseMouse = true;
        UseKeyboard = true;

        MapScreen = new MapScreen(world.CurrentMap, MapSize.X, MapSize.Y);
        MapScreen.OnTileMouseOver += OnTileMouseOver;
        MapScreen.OnTileClicked += OnTileClicked;
        MarginContainer mapContainer = new MarginContainer("MAP", MapScreen);
        mapContainer.Position = new Point(0, 0);

        InhabitantInfoScreen = new InhabitantInfoScreen(InhabitantInfoSize.X, InhabitantInfoSize.Y, World.Hero);
        InhabitantInfoScreen.Position = new(mapContainer.Position.X + mapContainer.Width + 1, 0);

        LogScreen = new LogScreen(RootScreen.ScreenSize.X - 8, 6);
        MarginContainer logContainer = new MarginContainer("LOGS", LogScreen);
        logContainer.Position = new(0, mapContainer.Position.Y + mapContainer.Height);

        ContainedScreen.Children.Add(mapContainer);
        ContainedScreen.Children.Add(InhabitantInfoScreen);
        ContainedScreen.Children.Add(logContainer);

        SetState(new DefaultState(this, World, RootScreen));
    }

    public void PresentInvalidActionResult(CharacterAction action, ActionResult result)
    {
        LogScreen.PrintMessage($"{action.GetType().Name} failed with result {result.GetType().Name}");
    }

    public void SetState(MainScreenState newState)
    {
        State?.OnStateDeactivated();
        State = newState;
        newState.OnStateActivated();
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);
        if (!RootScreen.EventPresentationEngine.IsPresenting)
        {
            EventBag eventBag = new EventBag();
            RootScreen.Engine.Next(eventBag);
            if (eventBag.HasEvents())
                RootScreen.EventPresentationEngine.AddEvents(eventBag);
        } 
        else
        {
            RootScreen.EventPresentationEngine.Update(delta, World.CurrentMap.InhabitantExists(World.Hero));
            if (!RootScreen.EventPresentationEngine.IsPresenting)
            {
                State.OnFinishedPresentingEvents();
                UpdateUI();
            }
                
        }
    }

    private void UpdateUI()
    {
        InhabitantInfoScreen.UpdateView();
        MapScreen.UpdateView();
    }

    public void OnTileMouseOver(Point tilePosition)
    {
        State.OnTileMouseOver(tilePosition);
    }

    public void OnTileClicked(Point tilePosition)
    {
        State.OnTileClicked(tilePosition);
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (RootScreen.EventPresentationEngine.IsPresenting || !keyboard.HasKeysDown)
            return true;

        return State.ProcessKeyboard(keyboard);
    }
}