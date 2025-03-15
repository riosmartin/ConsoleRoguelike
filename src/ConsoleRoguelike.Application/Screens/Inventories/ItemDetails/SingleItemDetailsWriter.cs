using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public interface SingleItemDetailsWriter
{
    public void Write(Item item, ref int row, ControlHost controls);
}