using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class StealingState : MainScreenState
{
    private AnimatedScreenObject _animation;
    public StealingState(MainScreen mainScreen, 
                         World world, 
                         RootScreen rootScreen) : base(mainScreen, world, rootScreen)
    {
       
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
        _mainScreen.InhabitantInfoScreen.SetInhabitant(inhabitant);
        _animation.Position = _mainScreen.MapScreen.WorldToScreenPosition(tilePosition);
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.T))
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
        TileInhabitant target = _world.CurrentMap.GetKnownInhabitantAt(tilePosition);
        if (target is null || target is not Stealable stealable)
        {
            _mainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-nothing-to-steal"));
            return;
        }

        if (_world.CurrentMap.GetInhabitantPosition(_rootScreen.Session.Hero).Distance(tilePosition) > 1)
        {
            _mainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-too-far-to-steal"));
            return;
        }

        _rootScreen.StealingScreen.SetTarget(stealable);
        _rootScreen.SetActiveScreen(_rootScreen.StealingScreen);
    }
}