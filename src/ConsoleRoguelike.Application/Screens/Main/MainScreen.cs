using ConsoleRoguelike.Application.Commands;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Skills.Abilities;
using ConsoleRoguelike.GameRules.Events;
using SadConsole.Input;
using System.Diagnostics;

namespace ConsoleRoguelike.Application.Screens.Main;

public class MainScreen : MarginContainer, TopLevelScreen
{
    private static readonly Point MapSize = new Point(RootScreen.ScreenSize.X - 37, 33);
    private static readonly Point PlayerInfoSize = new Point(24, 27);
    private static readonly Point TargetSize = new Point(24, 12);
    public World World { get; private set; }
    public RootScreen RootScreen { get; private set; }
    public MapScreen MapScreen { get; private set; }
    public PlayerInfoScreen PlayerInfoScreen { get; private set; }
    public LogScreen LogScreen { get; private set; }
    public TargetScreen TargetScreen { get; private set; }

    public MainScreen(World world,
                      RootScreen rootScreen) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        World = world;
        RootScreen = rootScreen;
        UseMouse = true;
        UseKeyboard = true;

        MapScreen = new MapScreen(world.CurrentMap, MapSize.X, MapSize.Y);
        MapScreen.OnTileMouseOver += OnTileMouseOver;
        MarginContainer mapContainer = new MarginContainer("MAP", MapScreen);
        mapContainer.Position = new Point(0, 0);

        PlayerInfoScreen = new PlayerInfoScreen(PlayerInfoSize.X, PlayerInfoSize.Y, World.Hero);
        //PlayerInfoScreen = new PlayerInfoScreen(PlayerInfoSize.X, PlayerInfoSize.Y, World.CurrentMap.Inhabitants.Where(x => x.Object is Character).Select(x => x.Object as Character).Single(x =>  x.Name == "Julius"));
        MarginContainer playerInfoContainer = new MarginContainer("PLAYER", PlayerInfoScreen);
        playerInfoContainer.Position = new(mapContainer.Position.X + mapContainer.Width + 1, 0);

        LogScreen = new LogScreen(mapContainer.Width - 4, 6);
        MarginContainer logContainer = new MarginContainer("LOGS", LogScreen);
        logContainer.Position = new(0, mapContainer.Position.Y + mapContainer.Height);

        TargetScreen = new TargetScreen(TargetSize.X, TargetSize.Y, World.CurrentMap);
        MarginContainer targetContainer = new MarginContainer("TARGET", TargetScreen);
        targetContainer.Position = new(logContainer.Position.X + logContainer.Width + 1, playerInfoContainer.Position.Y + playerInfoContainer.Height);

        ContainedScreen.Children.Add(mapContainer);
        ContainedScreen.Children.Add(playerInfoContainer);
        ContainedScreen.Children.Add(logContainer);
        ContainedScreen.Children.Add(targetContainer);
    }

    public void PresentInvalidActionResult(CharacterAction action, ActionResult result)
    {
        LogScreen.PrintMessage($"{action.GetType().Name} failed with result {result.GetType().Name}");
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
                UpdateUI();
        }
    }

    private void UpdateUI()
    {
        PlayerInfoScreen.UpdateView();
        MapScreen.UpdateView();
    }

    public void OnTileMouseOver(Point tilePosition)
    {
        TargetScreen.SetTarget(tilePosition);
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (RootScreen.EventPresentationEngine.IsPresenting || !keyboard.HasKeysDown)
            return true;

        Command command = null;

        if (World.TurnQueue.Current.Id != World.Hero.Id)
            return false;

        if (keyboard.IsKeyPressed(Keys.W))
        {
            command = new WalkCommand(new Point(0, -1));
        }
        else if (keyboard.IsKeyPressed(Keys.S))
        {
            command = new WalkCommand(new Point(0, 1));
        }
        else if (keyboard.IsKeyPressed(Keys.A))
        {
            command = new WalkCommand(new Point(-1, 0));
        }
        else if (keyboard.IsKeyPressed(Keys.D))
        {
            command = new WalkCommand(new Point(1, 0));
        }
        else if (keyboard.IsKeyPressed(Keys.Space))
        {
            command = new PassCommand();
        }
        else if (keyboard.IsKeyPressed(Keys.I))
        {
            RootScreen.OpenInventory();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.G))
        {
            command = new PickUpItemsCommand();       
        }
        else if (keyboard.IsKeyPressed(Keys.H))
        {
            World.Hero.SetNextAction(new CastSelfTargetAbilityAction(World.Hero, new SelfHealingAbility()));
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.Escape))
        {
            Game.Instance.MonoGameInstance.Exit();
        }

        if (command is not null)
        {
            command.Execute(World, RootScreen);
            return true;
        }

        return false;
    }
}