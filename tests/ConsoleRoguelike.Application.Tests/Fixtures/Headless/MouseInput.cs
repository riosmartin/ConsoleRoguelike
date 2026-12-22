using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// Simulates mouse clicks on a screen surface through SadConsole's own mouse processing,
/// so the surface's MouseButtonClicked handlers run exactly as in the game.
/// </summary>
public static class MouseInput
{
    private static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(16);

    public static void Scroll(IScreenObject screen, IScreenSurface surface, Point cell, int delta)
    {
        HeadlessGameHost host = HeadlessGameHost.Start();
        IScreenObject previous = host.Screen;
        Point fontSize = surface.FontSize;
        Mouse mouse = new Mouse();
        try
        {
            host.Screen = screen;
            host.MouseState.ScreenPosition = surface.AbsoluteArea.Position + new Point(cell.X * fontSize.X + fontSize.X / 2,
                                                                                       cell.Y * fontSize.Y + fontSize.Y / 2);
            mouse.Update(Frame);
            mouse.Process();
            host.MouseState.MouseWheel += delta;
            mouse.Update(Frame);
            mouse.Process();
        }
        finally
        {
            host.Screen = previous;
            host.MouseState.MouseWheel = 0;
            host.MouseState.ScreenPosition = Point.Zero;
        }
    }

    public static void Drag(IScreenObject screen, IScreenSurface surface, Point start, Point end, Action whileHeld = null)
    {
        HeadlessGameHost host = HeadlessGameHost.Start();
        IScreenObject previous = host.Screen;
        Point size = surface.FontSize;
        Mouse mouse = new Mouse();
        try
        {
            host.Screen = screen;
            void Move(Point cell, bool pressed)
            {
                host.MouseState.ScreenPosition = surface.AbsoluteArea.Position + new Point(cell.X * size.X + size.X / 2, cell.Y * size.Y + size.Y / 2);
                host.MouseState.IsLeftButtonDown = pressed;
                mouse.Update(Frame);
                mouse.Process();
            }

            Move(start, false);
            Move(start, true);
            Move(end, true);
            whileHeld?.Invoke();
            Move(end, false);
            Move(start, false);
        }
        finally
        {
            host.Screen = previous;
            host.MouseState.IsLeftButtonDown = false;
            host.MouseState.ScreenPosition = Point.Zero;
        }
    }

    /// <summary>
    /// Left-clicks the given cell of <paramref name="surface"/>.
    /// </summary>
    public static void Click(IScreenSurface surface, Point cell)
    {
        //Like a real pointer, the mouse first rests over the cell (controls such as buttons need it) and then clicks.
        MoveTo(surface, cell);

        HeadlessGameHost host = HeadlessGameHost.Start();
        Point fontSize = surface.FontSize;
        Point absolutePixel = surface.AbsoluteArea.Position + new Point(cell.X * fontSize.X + fontSize.X / 2, cell.Y * fontSize.Y + fontSize.Y / 2);
        Mouse mouse = new Mouse();

        host.MouseState.ScreenPosition = absolutePixel;
        host.MouseState.IsLeftButtonDown = true;
        mouse.Update(Frame);
        surface.ProcessMouse(new MouseScreenObjectState(surface, mouse));

        host.MouseState.IsLeftButtonDown = false;
        mouse.Update(Frame);
        surface.ProcessMouse(new MouseScreenObjectState(surface, mouse));

        host.MouseState.ScreenPosition = Point.Zero;
    }

    /// <summary>
    /// Moves the mouse, without clicking, over the given cell of <paramref name="surface"/>.
    /// </summary>
    public static void MoveTo(IScreenSurface surface, Point cell)
    {
        HeadlessGameHost host = HeadlessGameHost.Start();
        Point fontSize = surface.FontSize;
        Mouse mouse = new Mouse();

        host.MouseState.IsLeftButtonDown = false;
        host.MouseState.ScreenPosition = surface.AbsoluteArea.Position + new Point(cell.X * fontSize.X + fontSize.X / 2, cell.Y * fontSize.Y + fontSize.Y / 2);
        mouse.Update(Frame);
        surface.ProcessMouse(new MouseScreenObjectState(surface, mouse));
    }

    /// <summary>
    /// Moves the mouse out of <paramref name="surface"/> (after <see cref="MoveTo"/>), which raises its mouse exit.
    /// </summary>
    public static void MoveAway(IScreenSurface surface)
    {
        HeadlessGameHost host = HeadlessGameHost.Start();
        Mouse mouse = new Mouse();

        host.MouseState.IsLeftButtonDown = false;
        host.MouseState.ScreenPosition = surface.AbsoluteArea.Position - new Point(surface.FontSize.X * 2, surface.FontSize.Y * 2);
        mouse.Update(Frame);
        surface.ProcessMouse(new MouseScreenObjectState(surface, mouse));
        host.MouseState.ScreenPosition = Point.Zero;
    }
}
