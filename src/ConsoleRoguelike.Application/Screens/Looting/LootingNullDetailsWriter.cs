using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class LootingNullDetailsWriter : NullDetailsWriter
{
    public void Write(ref int row, ControlHost controls)
    {
        ListDetailsWriterUtils.CreateDefaultLabel($"[G] Pick all up", new Point(1, 1), ColorExtensions.DetailsActionColor, controls);
    }
}