using SadConsole;
using SadConsole.Renderers;

namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// Render step that draws nothing.
/// </summary>
public class TestRenderStep : IRenderStep
{
    public string Name => "headless";
    public uint SortOrder { get; set; }

    public void Composing(IRenderer renderer, IScreenSurface screenObject)
    {

    }

    public bool Refresh(IRenderer renderer, IScreenSurface screenObject, bool backingTextureChanged, bool isForced)
    {
        return false;
    }

    public void Render(IRenderer renderer, IScreenSurface screenObject)
    {

    }

    public void Reset()
    {

    }

    public void SetData(object data)
    {

    }

    public void Dispose()
    {

    }
}
