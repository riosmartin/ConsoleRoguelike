using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Lists.Details;

public interface ElementDetailsWriter<ElementType>
{
    public void Write(ElementType element, ref int row, ControlHost controls, ScreenSurface screenSurface);
}