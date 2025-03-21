using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Lists.Details;

public interface NullDetailsWriter
{
    public void Write(ref int row, ControlHost controls);
}