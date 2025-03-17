using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class DefaultMultipleItemWriter : MultipleItemDetailsWriter
{

    public void Write(List<ItemStack> itemStacks, ref int row, ControlHost controls)
    {
        int itemCount = 0;
        float totalWeight = 0;
        int totalValue = 0;
        foreach (ItemStack itemStack in itemStacks)
        {
            itemCount += itemStack.Count();
            totalValue += itemStack.Value;
            totalWeight += itemStack.Weight;
        }

        ItemDetailsWriterUtils.CreateDefaultLabel($"{itemCount} Items selected", new Point(1, row++), Color.AnsiWhite, controls);
        row++;
        ItemDetailsWriterUtils.CreateCompoundLabel($"Weight", Color.AnsiWhite, $"{totalWeight}kg", Color.AnsiWhite, new Point(1, row++), controls);
        ItemDetailsWriterUtils.CreateCompoundLabel($"Value", Color.AnsiWhite, $"${totalValue}", Color.AnsiYellowBright, new Point(1, row++), controls);
        
        row++;
    }
}