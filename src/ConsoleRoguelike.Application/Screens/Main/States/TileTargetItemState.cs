using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class TileTargetItemState : MainScreenState
{
    private ScreenSurface _cursor;
    private readonly UsableOnTileItem _item;
    public TileTargetItemState(MainScreen mainScreen, 
                               World world, 
                               RootScreen rootScreen,
                               UsableOnTileItem item) : base(mainScreen, world, rootScreen)
    {
        _item = item;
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
        _cursor.IsVisible = !_world.CurrentMap.IsOutOfBounds(tilePosition);
        if (!_cursor.IsVisible)
            return;

        _cursor.Position = _mainScreen.MapScreen.WorldToScreenPosition(tilePosition);
        SetTargetValidity(_cursor, IsValidTargetAction(new UseItemOnTileAction(_item, tilePosition, _world.GetKnownInhabitantAt(tilePosition))));
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Escape))
        {
            _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
            return true;
        }
        return false;
    }

    public override void OnFinishedPresentingEvents()
    {
        
    }

    public override void OnWorldUpdated()
    {
        if (!_rootScreen.Session.Hero.HasItem((Item)_item))
            _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
        else if (_mainScreen.MapScreen.HoveredPosition is Point hoveredPosition)
            OnTileMouseOver(hoveredPosition);
    }

    public override void OnTileClicked(Point tilePosition)
    {
        if (RefuseIfTargetMoved(tilePosition))
            return;

        _rootScreen.Session.SubmitAction(new UseItemOnTileAction(_item, tilePosition, _world.GetKnownInhabitantAt(tilePosition)));
        _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
    }
}
