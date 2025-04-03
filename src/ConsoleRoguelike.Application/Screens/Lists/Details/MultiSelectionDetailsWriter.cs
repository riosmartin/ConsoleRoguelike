using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Lists.Details;

public interface MultiSelectionDetailsWriter<ParentType, ChildType>
{
    public void Write(List<ParentType> parents, List<ChildType> children, ref int row, ControlHost controls, ScreenSurface screenSurface);
}