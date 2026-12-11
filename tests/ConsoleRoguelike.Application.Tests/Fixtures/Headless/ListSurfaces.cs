using ConsoleRoguelike.Application.Screens;

namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// The clickable surfaces of a list screen (see <c>ListScreen</c>): its contained screen holds the header,
/// the rows (contents) and the expand/collapse selector column, in that order.
/// </summary>
public static class ListSurfaces
{
    public static IScreenSurface Contents(MarginContainer listScreen)
    {
        return (IScreenSurface)listScreen.ContainedScreen.Children[1];
    }

    public static IScreenSurface Selector(MarginContainer listScreen)
    {
        return (IScreenSurface)listScreen.ContainedScreen.Children[2];
    }

    public static void ClickRow(MarginContainer listScreen, int visibleRow)
    {
        MouseInput.Click(Contents(listScreen), new Point(2, visibleRow));
    }

    public static void ToggleRow(MarginContainer listScreen, int visibleRow)
    {
        MouseInput.Click(Selector(listScreen), new Point(0, visibleRow));
    }
}
