using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main.States;

/// <summary>
/// The player chooses who to attack next to the hero. It is the only way to start a melee fight with a peaceful character.
/// </summary>
public class AttackState : MainScreenState
{
    private AnimatedScreenObject _animation;
    public AttackState(MainScreen mainScreen, 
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
        if (keyboard.IsKeyPressed(Keys.F))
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
        if (target is null || target == _rootScreen.Session.Hero || !target.CanBeAttacked())
        {
            _mainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-nothing-to-attack"));
            return;
        }

        if (!_world.CurrentMap.GetInhabitantPosition(_rootScreen.Session.Hero).IsAdjacent(tilePosition))
        {
            _mainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-too-far-to-attack"));
            return;
        }

        _rootScreen.Session.SubmitAction(new MeleeAttackAction(tilePosition));
    }
}
