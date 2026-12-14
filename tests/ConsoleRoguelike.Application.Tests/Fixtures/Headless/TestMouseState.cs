using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// Mouse state controlled by the tests (see <see cref="MouseInput"/>). By default it never moves nor clicks.
/// </summary>
public class TestMouseState : IMouseState
{
    public bool IsLeftButtonDown { get; set; }
    public bool IsMiddleButtonDown => false;
    public bool IsRightButtonDown => false;
    public int MouseWheel { get; set; }
    public Point ScreenPosition { get; set; } = Point.Zero;

    public void Refresh()
    {

    }
}
