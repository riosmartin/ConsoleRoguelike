using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class TileTargetAbilityState : MainScreenState
{
    private AnimatedScreenObject _animation;
    private readonly TileTargetAbility _ability;
    public TileTargetAbilityState(MainScreen mainScreen, 
                                  World world, 
                                  RootScreen rootScreen,
                                  TileTargetAbility ability) : base(mainScreen, world, rootScreen)
    {
        _ability = ability;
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
        TileInhabitant inhabitant = _world.CurrentMap.GetKnownInhabitantAt(tilePosition);
        if (inhabitant is not null)
            _mainScreen.InhabitantInfoScreen.SetInhabitant(inhabitant);
        else
            _mainScreen.InhabitantInfoScreen.SetInhabitant(_rootScreen.Session.Hero);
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

    public override void OnTileClicked(Point tilePosition)
    {
        if (RefuseIfTargetMoved(tilePosition))
            return;

        _rootScreen.Session.SubmitAction(new CastTileTargetAbilityAction(_ability, tilePosition, _world.CurrentMap.GetKnownInhabitantAt(tilePosition)));
        _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
    }
}