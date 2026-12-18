using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class LookAtState : MainScreenState
{
    private AnimatedScreenObject _animation;
    public LookAtState(MainScreen mainScreen, 
                       World world, 
                       RootScreen rootScreen) : base(mainScreen, world, rootScreen)
    {
       
    }

    public override void OnStateActivated()
    {
        _animation = StartTargetCursor();
        if (_mainScreen.MapScreen.HoveredPosition is Point hoveredPosition)
            OnTileMouseOver(hoveredPosition);
    }

    public override void OnStateDeactivated()
    {
        StopTargetCursor(_animation);
    }

    public override void OnTileMouseOver(Point tilePosition)
    {
        TileInhabitant inhabitant = _world.CurrentMap.GetKnownInhabitantAt(tilePosition);
        _mainScreen.InhabitantInfoScreen.SetInhabitant(inhabitant);
        _animation.Position = _mainScreen.MapScreen.WorldToScreenPosition(tilePosition);
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        return false;
    }

    public override void OnFinishedPresentingEvents()
    {
        
    }

    public override void OnTileClicked(Point tilePosition)
    {
    }
}
