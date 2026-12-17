using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class TileTargetItemState : MainScreenState
{
    private AnimatedScreenObject _animation;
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
        _animation = StartTargetCursor();
    }

    public override void OnStateDeactivated()
    {
        StopTargetCursor(_animation);
    }

    public override void OnTileMouseOver(Point tilePosition)
    {
        _animation.Position = _mainScreen.MapScreen.WorldToScreenPosition(tilePosition);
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
    }

    public override void OnTileClicked(Point tilePosition)
    {
        if (RefuseIfTargetMoved(tilePosition))
            return;

        _rootScreen.Session.SubmitAction(new UseItemOnTileAction(_item, tilePosition, _world.CurrentMap.GetKnownInhabitantAt(tilePosition)));
        _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
    }
}