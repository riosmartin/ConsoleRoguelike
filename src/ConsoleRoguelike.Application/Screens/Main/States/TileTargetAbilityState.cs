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
    public TileTargetAbility Ability => _ability;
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
        _mainScreen.MapScreen.ClearProjectilePath();
    }

    public override void OnTileMouseOver(Point tilePosition)
    {
        if (_world.CurrentMap.IsOutOfBounds(tilePosition))
        {
            _mainScreen.MapScreen.ClearProjectilePath();
            _animation.IsVisible = false;
            return;
        }
        _animation.IsVisible = true;
        if (_ability is ProjectileAbility && _world.CurrentMap.InhabitantExists(_rootScreen.Session.Hero))
            DrawProjectilePreview(tilePosition, _ability.Range);
        else
            _mainScreen.MapScreen.ClearProjectilePath();
        TileInhabitant inhabitant = _world.GetKnownInhabitantAt(tilePosition);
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
        if (_ability is ProjectileAbility && (_world.CurrentMap.IsOutOfBounds(tilePosition) || !_world.CanSee(_rootScreen.Session.Hero, tilePosition) || _ability.ValidateCasting(_rootScreen.Session.Hero, tilePosition, _world) is not ConsoleRoguelike.GameRules.Characters.Actions.Results.SuccessfulActionResult))
            return;
        if (RefuseIfTargetMoved(tilePosition))
            return;

        _rootScreen.Session.SubmitAction(new CastTileTargetAbilityAction(_ability, tilePosition, _world.GetKnownInhabitantAt(tilePosition)));
        _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
    }
}