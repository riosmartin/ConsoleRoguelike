using SadConsole.Input;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;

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

    protected ScreenSurface StartTargetCursor()
    {
        MapScreen map = _mainScreen.MapScreen;
        ColoredGlyph glyph = new ColoredGlyph(Color.White, Color.Transparent, 9);
        ScreenSurface cursor = new ScreenSurface(1, 1, new ColoredGlyphBase[] { glyph });
        cursor.UseMouse = false;
        cursor.Position = map.WorldToScreenPosition(map.GetInhabitantPosition(_rootScreen.Session.Hero));
        cursor.FontSize *= new Point(map.CameraZoom, map.CameraZoom);
        map.ContainedScreen.Children.Add(cursor);
        return cursor;
    }

    protected void SetTargetValidity(ScreenSurface cursor, bool isValid)
    {
        Color color = isValid ? Color.White : Color.Red;
        if (cursor.Surface[0].Foreground == color)
            return;

        cursor.SetForeground(0, 0, color);
        cursor.IsDirty = true;
    }

    protected bool IsValidTargetAction(CharacterAction action)
    {
        var hero = _rootScreen.Session.Hero;
        return _world.CurrentMap.InhabitantExists(hero) &&
            hero.HasEnoughResources(action.GetActionCosts(hero)) &&
            action.Validate(hero, _world) is SuccessfulActionResult;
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

    protected void StopTargetCursor(ScreenSurface cursor)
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
