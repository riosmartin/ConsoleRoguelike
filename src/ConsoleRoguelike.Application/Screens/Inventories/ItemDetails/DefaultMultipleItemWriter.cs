using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class DefaultMultipleItemWriter : MultipleItemDetailsWriter
{

    public void Write(List<ItemStack> itemStacks, ref int row, ControlHost controls)
    {
        int itemCount = 0;
        foreach (ItemStack itemStack in itemStacks)
        {
            itemCount += itemStack.Count();
        }

        ItemDetailsWriterUtils.CreateLabel($"{itemCount} Items selected", new Point(1, row++), Color.AnsiWhite, controls);
        row++;
    }
}