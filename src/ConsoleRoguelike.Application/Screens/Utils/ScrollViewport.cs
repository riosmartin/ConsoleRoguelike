using SadConsole.Quick;

namespace ConsoleRoguelike.Application.Screens.Utils;

/// <summary>
/// Common row-based scrolling calculations and mouse-wheel input for screen viewports.
/// Each screen provides the operation that scrolls and redraws its contents.
/// </summary>
public static class ScrollViewport
{
    public static int MaximumTop(int visibleRows, int totalRows) => Math.Max(0, totalRows - visibleRows);

    public static int ClampTop(long row, int visibleRows, int totalRows) => (int)Math.Clamp(row, 0, MaximumTop(visibleRows, totalRows));

    public static int KeepRowVisible(int top, int row, int visibleRows) => Math.Clamp(top, Math.Max(0, row - visibleRows + 1), row);

    public static void RegisterMouseWheel(Func<int, bool> scrollBy, params IScreenObject[] surfaces)
    {
        // SadConsole sends mouse input to the surface under the pointer, including child surfaces.
        foreach (IScreenObject surface in surfaces)
        {
            surface.WithMouse((_, state) =>
            {
                if (!state.IsOnScreenObject || state.Mouse.ScrollWheelValueChange == 0)
                    return false;

                // SadConsole reports the previous wheel value minus the current one.
                return scrollBy(Math.Sign(state.Mouse.ScrollWheelValueChange));
            });
        }
    }
}
