using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class DefaultItemStackWriter : ElementDetailsWriter<ItemStack>
{ 
    public void Write(ItemStack element, ref int row, ControlHost controls)
    {
        int itemCount = element.Children.Count;
        float totalWeight = element.Children.Sum(x => x.Weight);
        int totalValue = element.Children.Sum(x => x.Value);

        ListDetailsWriterUtils.CreateDefaultLabel($"{itemCount} Items selected", new Point(1, row++), Color.AnsiWhite, controls);
        row++;
        ListDetailsWriterUtils.CreateCompoundLabel($"Weight :", Color.AnsiWhite, $"{totalWeight}kg", Color.AnsiWhite, new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Value :", Color.AnsiWhite, $"${totalValue}", Color.AnsiYellowBright, new Point(1, row++), controls);

        row++;
    }
}