using ConsoleRoguelike.Application.Presentation.Identities.TimeModes;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;
using System.Diagnostics;

namespace ConsoleRoguelike.Application.Screens.Main;

public class MainScreen : MarginContainer, TopLevelScreen
{
    private static readonly Point MapSize = new Point(RootScreen.ScreenSize.X - 36, 35);
    private static readonly Point InhabitantInfoSize = new Point(RootScreen.ScreenSize.X - MapSize.X - 9, MapSize.Y);
    //How much of a frame catching up can take. One update is always handled, however long it takes.
    private static readonly TimeSpan CatchUpTime = TimeSpan.FromMilliseconds(8);
    public World World { get; private set; }
    public RootScreen RootScreen { get; private set; }
    public MapScreen MapScreen { get; private set; }
    public InhabitantInfoScreen InhabitantInfoScreen { get; private set; }
    public LogScreen LogScreen { get; private set; }
    public AbilityBarScreen AbilityBar { get; private set; }
    public MainScreenState State { get; private set; }
    private readonly HashSet<Keys> _ignoredKeys = new HashSet<Keys>();
    private bool _switchKeyHeld;
    private bool _showsQueuedAction;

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

        InhabitantInfoScreen = new InhabitantInfoScreen(InhabitantInfoSize.X, InhabitantInfoSize.Y, RootScreen.Session.Hero, RootScreen.Session.Hero, World, RootScreen.Session.IsAway, RootScreen.Session.IsWaitingForLivingPlayers, RootScreen.Session.IsActionQueued);
        InhabitantInfoScreen.OnSwitchTimeSignal += () => SwitchTime();
        InhabitantInfoScreen.Position = new(MapScreen.Position.X + MapScreen.Width + 1, 0);

        LogScreen = new LogScreen(RootScreen.ScreenSize.X - 44, 6);
        MarginContainer logContainer = new MarginContainer(GameTexts.Instance.Get("ui-log-title"), LogScreen);
        logContainer.Position = new(0, MapScreen.Position.Y + MapScreen.Height);

        ContainedScreen.Children.Add(MapScreen);
        ContainedScreen.Children.Add(InhabitantInfoScreen);
        ContainedScreen.Children.Add(logContainer);
        AbilityBar = new AbilityBarScreen(32, rootScreen);
        AbilityBar.OnAbilityHover += name => logContainer.SetTitle(name is null ? GameTexts.Instance.Get("ui-log-title") : $"{GameTexts.Instance.Get("ui-log-title")} - {name}");
        MarginContainer bar = new MarginContainer(GameTexts.Instance.Get("ui-ability-bar"), AbilityBar);
        bar.Position = new Point(logContainer.Width, logContainer.Position.Y);
        ContainedScreen.Children.Add(bar);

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
        ReceiveAndPresent(delta);
        AbilityBar.Refresh();

        //Something still shown after its frame, as an animation, makes the clock wait, so every player sees it whole.
        RootScreen.Session.SetPresenting(RootScreen.Session.IsContinuous() && RootScreen.EventPresentationEngine.IsPresenting);

        //It can change without an update, as when the action is sent or leaves the queue.
        bool isActionQueued = RootScreen.Session.IsActionQueued();
        if (isActionQueued != _showsQueuedAction)
        {
            _showsQueuedAction = isActionQueued;
            InhabitantInfoScreen.UpdateView();
        }
    }

    /// <summary>
    /// In turn-based time a frame either receives an update or presents events. In continuous time events are presented in the
    /// frame they arrive, and it catches up: it applies and presents one update after the other, until none is left or
    /// <see cref="CatchUpTime"/> is used up. It never applies several before presenting them, as presenters can't be behind the world.
    /// </summary>
    private void ReceiveAndPresent(TimeSpan delta)
    {
        Stopwatch frameTime = Stopwatch.StartNew();
        if (RootScreen.EventPresentationEngine.IsPresenting)
        {
            PresentEvents(delta);
            if (!RootScreen.Session.IsContinuous())
                return;
        }

        while (!RootScreen.EventPresentationEngine.IsPresenting)
        {
            if (!ReceiveUpdate() || !RootScreen.Session.IsContinuous())
                return;

            if (RootScreen.EventPresentationEngine.IsPresenting)
                PresentEvents(delta);
            if (frameTime.Elapsed >= CatchUpTime)
                return;
        }
    }

    /// <returns>Whether the world may have changed.</returns>
    private bool ReceiveUpdate()
    {
        TimeMode previousTimeMode = World.TimeMode;
        EventBag eventBag = new EventBag();
        bool changed = RootScreen.Session.Update(eventBag);

        //Who switches is told by its event. Nobody does when a tick failed.
        if (World.TimeMode != previousTimeMode && !eventBag.Events.Any(x => x is TimeModeChangedEvent or CombatTimeModeChangedEvent))
        {
            TimeModeIdentity identity = GameIdentities.Instance.TimeModeIdentityProvider.Get(World.TimeMode);
            LogScreen.PrintMessage(identity.GetChangedText());
        }

        if (eventBag.HasEvents())
        {
            RootScreen.EventPresentationEngine.AddEvents(eventBag);
            //The world has already changed, and the other screens take keys while the events are presented.
            RootScreen.OnWorldUpdated();
            return true;
        }

        if (changed)
            UpdateUI();
        return changed;
    }

    private void PresentEvents(TimeSpan delta)
    {
        //A dead hero watches one event at a time, but not in continuous time, where it would fall behind.
        bool chainPresentations = RootScreen.Session.IsContinuous() || World.CurrentMap.InhabitantExists(RootScreen.Session.Hero);
        RootScreen.EventPresentationEngine.Update(delta, chainPresentations);
        if (RootScreen.EventPresentationEngine.IsPresenting)
            return;

        State.OnFinishedPresentingEvents();
        UpdateUI();
    }

    public void UpdateUI()
    {
        InhabitantInfoScreen.UpdateView();
        MapScreen.SynchronizeInhabitants();
        MapScreen.UpdateView();
        RootScreen.OnWorldUpdated();
        RootScreen.TellIfWaiting();

        //Who is under a still mouse changes as they and the camera move.
        if (RootScreen.ActiveScreen == this && MapScreen.HoveredPosition is Point hoveredPosition)
            State.OnTileMouseOver(hoveredPosition);
    }

    /// <summary>
    /// Asks for the other way of passing time, from the key or the button. Only from the map, and not in a conversation.
    /// </summary>
    private bool SwitchTime()
    {
        if (RootScreen.ActiveScreen != this || !State.AllowsSwitchingTime || World.AllPlayersDead)
            return false;

        RootScreen.Session.SetTimeMode(RootScreen.Session.IsContinuous() ? TimeMode.TurnBased : TimeMode.Continuous);
        return true;
    }

    /// <summary>
    /// Asks for the next speed in that direction, from F2 (faster) and F1 (slower), stopping at the fastest and the slowest. Where time can be switched.
    /// </summary>
    private bool ChangeSpeed(int step)
    {
        int speed = World.Speed + step;
        if (RootScreen.ActiveScreen != this || !State.AllowsSwitchingTime || World.AllPlayersDead || !GameSpeed.IsValid(speed))
            return false;

        RootScreen.Session.SetSpeed(speed);
        return true;
    }

    /// <summary>
    /// When the map is opened with the key that switches time held, as it is also used by menus, it has to be pressed again.
    /// </summary>
    public void IgnoreHeldSwitchKey()
    {
        _switchKeyHeld = GameHost.Instance.Keyboard.KeysDown.Any(x => x.Key == GameplayKeyBindings.Time.Key);
    }

    /// <summary>
    /// The keys that are down now do nothing on the map until they are released, nor any other key meanwhile. It is for when
    /// the map appears or changes without the player choosing it, as the keys of the menus also move the hero.
    /// </summary>
    public void IgnoreHeldKeys()
    {
        if (RootScreen.ActiveScreen == this)
            _ignoredKeys.UnionWith(GameHost.Instance.Keyboard.KeysDown.Select(x => x.Key));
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
        _ignoredKeys.IntersectWith(keyboard.KeysDown.Select(x => x.Key));
        int abilitySlot = RootScreen.AbilityBindings.PressedSlot(keyboard);

        //Releasing Shift ends look mode even when no keys are down or events are still being shown.
        bool shiftHeld = keyboard.IsKeyDown(GameplayKeyBindings.Look.Key) || keyboard.IsKeyDown(Keys.RightShift);
        if (State is LookAtState && !shiftHeld)
            SetState(new DefaultState(this, World, RootScreen));

        //The host answers join requests at any moment, even while events are being shown.
        if (RootScreen.JoinRequestsScreen?.HandleKeyboard(keyboard) == true)
            return true;

        //Pausing can't wait for the presentation. Only the press counts: the repeats would keep switching.
        bool switchKeyPressed = !_switchKeyHeld && keyboard.IsKeyPressed(GameplayKeyBindings.Time.Key);
        _switchKeyHeld = keyboard.KeysDown.Any(x => x.Key == GameplayKeyBindings.Time.Key);
        if (switchKeyPressed && SwitchTime())
            return true;
        //Speed 1 is the fastest: F2 goes towards it and F1 towards the slowest.
        if (keyboard.IsKeyPressed(GameplayKeyBindings.Faster.Key) && ChangeSpeed(-1))
            return true;
        if (keyboard.IsKeyPressed(GameplayKeyBindings.Slower.Key) && ChangeSpeed(1))
            return true;

        if (keyboard.IsKeyPressed(GameplayKeyBindings.LogUp.Key))
        {
            LogScreen.Scroll(-LogScreen.Height);
            return true;
        }
        if (keyboard.IsKeyPressed(GameplayKeyBindings.LogDown.Key))
        {
            LogScreen.Scroll(LogScreen.Height);
            return true;
        }
        if (keyboard.IsKeyPressed(GameplayKeyBindings.LogEnd.Key))
        {
            LogScreen.Scroll(int.MaxValue);
            return true;
        }

        if (RootScreen.IsInputBlocked || _ignoredKeys.Count > 0 || !keyboard.HasKeysDown)
            return true;

        if (State is DefaultState && shiftHeld && World.CurrentMap.InhabitantExists(RootScreen.Session.Hero))
        {
            SetState(new LookAtState(this, World, RootScreen));
            return true;
        }

        if (State is DefaultState && abilitySlot >= 0)
        {
            if (World.CurrentMap.InhabitantExists(RootScreen.Session.Hero) && RootScreen.AbilityBindings.Get(abilitySlot) is { } ability)
                RootScreen.ActivateAbility(ability);
            return true;
        }

        return State.ProcessKeyboard(keyboard);
    }
}
