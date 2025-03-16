using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public interface MultipleItemDetailsWriter
{
    public void Write(List<ItemStack> itemStacks, ref int row, ControlHost controls);
}