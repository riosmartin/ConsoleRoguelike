using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class InventoryNullDetailsWriter : NullDetailsWriter
{
    public void Write(ref int row, ControlHost controls)
    {
        ListDetailsWriterUtils.CreateDefaultLabel($"No Item selected", new Point(1, 1), Color.AnsiWhite, controls);
    }
}