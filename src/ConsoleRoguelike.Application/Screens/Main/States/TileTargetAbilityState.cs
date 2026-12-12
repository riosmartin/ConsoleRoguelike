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
        Point targetPosition = _mainScreen.MapScreen.WorldToScreenPosition(_mainScreen.MapScreen.GetInhabitantPosition(_rootScreen.Session.Hero));
        ICellSurface[] surfaces = new ICellSurface[1];
        ColoredGlyph targetGlyph = new ColoredGlyph(Color.Red, Color.Black, 'X');
        surfaces[0] = new CellSurface(1, 1, new ColoredGlyphBase[] { targetGlyph });

        _animation = new AnimatedScreenObject("Animation", surfaces);
        _animation.Repeat = true;
        _animation.Position = targetPosition;
        _animation.AnimationDuration = TimeSpan.FromSeconds(1);
        _animation.FontSize = _animation.FontSize * new Point(_mainScreen.MapScreen.CameraZoom, _mainScreen.MapScreen.CameraZoom);
        _rootScreen.MainScreen.MapScreen.ContainedScreen.Children.Add(_animation);
        _animation.Start();
    }

    public override void OnStateDeactivated()
    {
        _animation.Dispose();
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
        return false;
    }

    public override void OnFinishedPresentingEvents()
    {
        
    }

    public override void OnTileClicked(Point tilePosition)
    {
        _rootScreen.Session.SubmitAction(new CastTileTargetAbilityAction(_ability, tilePosition));
        _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
    }
}