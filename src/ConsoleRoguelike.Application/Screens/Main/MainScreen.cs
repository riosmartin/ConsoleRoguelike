using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main;

public class MainScreen : MarginContainer, TopLevelScreen
{
    private static readonly Point MapSize = new Point(RootScreen.ScreenSize.X - 36, 35);
    private static readonly Point InhabitantInfoSize = new Point(RootScreen.ScreenSize.X - MapSize.X - 9, MapSize.Y);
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

        MapScreen = new MapScreen(world.CurrentMap, rootScreen.Session, MapSize.X, MapSize.Y);
        MapScreen.OnTileMouseOver += OnTileMouseOver;
        MapScreen.OnTileClicked += OnTileClicked;
        MapScreen.Position = new Point(0, 0);

        InhabitantInfoScreen = new InhabitantInfoScreen(InhabitantInfoSize.X, InhabitantInfoSize.Y, RootScreen.Session.Hero, RootScreen.Session.Hero, World, RootScreen.Session.IsAway);
        InhabitantInfoScreen.Position = new(MapScreen.Position.X + MapScreen.Width + 1, 0);

        LogScreen = new LogScreen(RootScreen.ScreenSize.X - 8, 6);
        MarginContainer logContainer = new MarginContainer(GameTexts.Instance.Get("ui-log-title"), LogScreen);
        logContainer.Position = new(0, MapScreen.Position.Y + MapScreen.Height);

        ContainedScreen.Children.Add(MapScreen);
        ContainedScreen.Children.Add(InhabitantInfoScreen);
        ContainedScreen.Children.Add(logContainer);

        SetState(new DefaultState(this, World, RootScreen));
    }

    public void PresentInvalidActionResult(CharacterAction action, ActionResult result)
    {
        LogScreen.PrintMessage(ErrorTexts.Get(result));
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
            bool changed = RootScreen.Session.Update(eventBag);
            if (eventBag.HasEvents())
            {
                RootScreen.EventPresentationEngine.AddEvents(eventBag);
                //The world has already changed, and the other screens take keys while the events are presented.
                RootScreen.OnWorldUpdated();
            }
            else if (changed)
                UpdateUI();
        } 
        else
        {
            RootScreen.EventPresentationEngine.Update(delta, World.CurrentMap.InhabitantExists(RootScreen.Session.Hero));
            if (!RootScreen.EventPresentationEngine.IsPresenting)
            {
                State.OnFinishedPresentingEvents();
                UpdateUI();
            }
                
        }
    }

    public void UpdateUI()
    {
        InhabitantInfoScreen.UpdateView();
        MapScreen.UpdateView();
        RootScreen.OnWorldUpdated();
    }

    public void OnTileMouseOver(Point tilePosition)
    {
        State.OnTileMouseOver(tilePosition);
    }

    public void OnTileClicked(Point tilePosition)
    {
        if (RootScreen.ActiveScreen == this)
            State.OnTileClicked(tilePosition);
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        //The host answers join requests at any moment, even while events are being shown.
        if (RootScreen.JoinRequestsScreen?.HandleKeyboard(keyboard) == true)
            return true;

        if (RootScreen.EventPresentationEngine.IsPresenting || !keyboard.HasKeysDown)
            return true;

        return State.ProcessKeyboard(keyboard);
    }
}