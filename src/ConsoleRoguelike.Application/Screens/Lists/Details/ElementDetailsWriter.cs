using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Lists.Details;

public interface ElementDetailsWriter<ElementType>
{
    public void Write(ElementType element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface);
}