using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class StealingState : MainScreenState
{
    private ScreenSurface _cursor;
    public StealingState(MainScreen mainScreen, 
                         World world, 
                         RootScreen rootScreen) : base(mainScreen, world, rootScreen)
    {
       
    }

    public override void OnStateActivated()
    {
        _cursor = StartTargetCursor();
        OnTileMouseOver(_mainScreen.MapScreen.HoveredPosition ?? _world.CurrentMap.GetInhabitantPosition(_rootScreen.Session.Hero));
    }

    public override void OnStateDeactivated()
    {
        StopTargetCursor(_cursor);
    }

    public override void OnTileMouseOver(Point tilePosition)
    {
        TileInhabitant inhabitant = _world.GetKnownInhabitantAt(tilePosition);
        _mainScreen.InhabitantInfoScreen.SetInhabitant(inhabitant);
        _cursor.Position = _mainScreen.MapScreen.WorldToScreenPosition(tilePosition);
        _cursor.IsVisible = !_world.CurrentMap.IsOutOfBounds(tilePosition);
        SetTargetValidity(_cursor, CanStealFrom(tilePosition, inhabitant));
    }

    public override void OnWorldUpdated()
    {
        if (_mainScreen.MapScreen.HoveredPosition is Point hoveredPosition)
            OnTileMouseOver(hoveredPosition);
    }

    private bool CanStealFrom(Point tilePosition, TileInhabitant inhabitant)
    {
        var hero = _rootScreen.Session.Hero;
        return inhabitant is Stealable && _world.CurrentMap.InhabitantExists(hero) &&
            _world.CurrentMap.GetInhabitantPosition(hero).Distance(tilePosition) <= 1;
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.T) || keyboard.IsKeyPressed(Keys.Escape))
        {
            _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
            return true;
        }
        return false;
    }

    public override void OnFinishedPresentingEvents()
    {
        
    }

    public override void OnTileClicked(Point tilePosition)
    {
        if (RefuseIfTargetMoved(tilePosition))
            return;

        _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
        TileInhabitant target = _world.GetKnownInhabitantAt(tilePosition);
        if (target is null || target is not Stealable stealable)
        {
            _mainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-nothing-to-steal"));
            return;
        }

        if (!CanStealFrom(tilePosition, target))
        {
            _mainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-too-far-to-steal"));
            return;
        }

        _rootScreen.OpenStealingScreen(stealable);
    }
}
