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
        Point targetPosition = _mainScreen.MapScreen.WorldToScreenPosition(_mainScreen.MapScreen.GetInhabitantPosition(_world.Hero));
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
        TileInhabitant inhabitant = _world.CurrentMap.GetInhabitantAt(tilePosition);
        _mainScreen.InhabitantInfoScreen.SetInhabitant(inhabitant);
        _animation.Position = _mainScreen.MapScreen.WorldToScreenPosition(tilePosition);
        _mainScreen.LogScreen.PrintMessage($"Current position : {_animation.Position}");
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.L))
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
        _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
    }
}