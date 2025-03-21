using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class DefaultItemStackWriter : ElementDetailsWriter<ItemStack>
{ 
    public void Write(ItemStack element, ref int row, ControlHost controls)
    {
        int itemCount = element.Items.Count;
        float totalWeight = element.Items.Sum(x => x.Weight);
        int totalValue = element.Items.Sum(x => x.Value);

        ItemDetailsWriterUtils.CreateDefaultLabel($"{itemCount} Items selected", new Point(1, row++), Color.AnsiWhite, controls);
        row++;
        ItemDetailsWriterUtils.CreateCompoundLabel($"Weight", Color.AnsiWhite, $"{totalWeight}kg", Color.AnsiWhite, new Point(1, row++), controls);
        ItemDetailsWriterUtils.CreateCompoundLabel($"Value", Color.AnsiWhite, $"${totalValue}", Color.AnsiYellowBright, new Point(1, row++), controls);

        row++;
    }
}