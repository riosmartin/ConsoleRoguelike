using SadConsole.Input;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public abstract class MainScreenState
{
    protected readonly MainScreen _mainScreen;
    protected readonly World _world;
    protected readonly RootScreen _rootScreen;

    protected MainScreenState(MainScreen mainScreen, World world, RootScreen rootScreen)
    {
        _mainScreen = mainScreen ?? throw new ArgumentNullException(nameof(mainScreen));
        _world = world ?? throw new ArgumentNullException(nameof(world));
        _rootScreen = rootScreen ?? throw new ArgumentNullException(nameof(rootScreen));
    }

    protected AnimatedScreenObject StartTargetCursor()
    {
        MapScreen map = _mainScreen.MapScreen;
        ColoredGlyph glyph = new ColoredGlyph(Color.Red, Color.Transparent, 9);
        CellSurface surface = new CellSurface(1, 1, new ColoredGlyphBase[] { glyph });
        AnimatedScreenObject cursor = new AnimatedScreenObject("Target cursor", new ICellSurface[] { surface });
        cursor.Repeat = true;
        cursor.UseMouse = false;
        cursor.Position = map.WorldToScreenPosition(map.GetInhabitantPosition(_rootScreen.Session.Hero));
        cursor.AnimationDuration = TimeSpan.FromSeconds(1);
        cursor.FontSize *= new Point(map.CameraZoom, map.CameraZoom);
        map.ContainedScreen.Children.Add(cursor);
        cursor.Start();
        return cursor;
    }

    protected ProjectilePath DrawProjectilePreview(Point target, int range)
    {
        Point origin = _world.CurrentMap.GetInhabitantPosition(_rootScreen.Session.Hero);
        ProjectilePath path = ProjectilePath.Trace(_world, origin, target, knownOnly: true);
        List<Point> reachableCells = path.Cells.TakeWhile(cell => origin.Distance(cell) <= range).ToList();
        Point? blocker = path.Blocker == target && path.ImpactTarget?.CanBeAttacked() == true ? null : path.Blocker;
        bool uncertain = path.Uncertain || origin.Distance(target) > range || !_world.CanSee(_rootScreen.Session.Hero, target);
        _mainScreen.MapScreen.DrawProjectilePath(reachableCells, blocker, uncertain);
        return path;
    }

    protected void StopTargetCursor(AnimatedScreenObject cursor)
    {
        _mainScreen.MapScreen.ContainedScreen.Children.Remove(cursor);
        cursor.Dispose();
    }

    /// <summary>
    /// Whether time can be switched from this state. It can while targeting or looking.
    /// </summary>
    public virtual bool AllowsSwitchingTime => true;

    /// <summary>
    /// In continuous time, a click on a cell whose occupant just changed doesn't aim at anyone: the player meant who was there.
    /// The state stays, to click again.
    /// </summary>
    /// <returns>Whether the click was refused.</returns>
    protected bool RefuseIfTargetMoved(Point tilePosition)
    {
        if (!_rootScreen.Session.IsContinuous() || !_mainScreen.MapScreen.OccupantJustChanged(tilePosition))
            return false;

        _mainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-target-moved"));
        return true;
    }

    /// <summary>
    /// Called as soon as the world changes, also while another screen is open. By default nothing has to change.
    /// </summary>
    public virtual void OnWorldUpdated()
    {

    }

    public abstract void OnStateActivated();
    public abstract void OnStateDeactivated();
    public abstract bool ProcessKeyboard(Keyboard keyboard);
    public abstract void OnTileMouseOver(Point tilePosition);
    public abstract void OnFinishedPresentingEvents();
    public abstract void OnTileClicked(Point tilePosition);
}