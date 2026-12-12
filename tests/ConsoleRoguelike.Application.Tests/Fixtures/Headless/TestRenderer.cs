using SadConsole;
using SadConsole.Renderers;

namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// Renderer that draws nothing.
/// </summary>
public class TestRenderer : IRenderer
{
    public string Name { get; set; } = "headless";
    public bool IsForced { get; set; }
    public byte Opacity { get; set; } = 255;
    public ITexture Output => null;
    public List<IRenderStep> Steps { get; set; } = new List<IRenderStep>();

    /// <summary>
    /// Whether the surface let its renderer go, as it does when it is disposed.
    /// </summary>
    public bool IsDisposed { get; private set; }

    public void Refresh(IScreenSurface surface, bool force = false)
    {

    }

    public void Render(IScreenSurface surface)
    {

    }

    public void Dispose()
    {
        IsDisposed = true;
    }
}
