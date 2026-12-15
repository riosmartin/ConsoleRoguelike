using SadConsole.Input;
using ConsoleRoguelike.GameRules.Worlds;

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

    protected void StopTargetCursor(AnimatedScreenObject cursor)
    {
        _mainScreen.MapScreen.ContainedScreen.Children.Remove(cursor);
        cursor.Dispose();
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