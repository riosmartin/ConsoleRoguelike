using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class InventoryNullDetailsWriter : NullDetailsWriter
{
    public void Write(ref int row, ControlHost controls)
    {
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-no-item-selected"), new Point(1, 1), ColorExtensions.DetailsTitleColor, controls);
    }
}