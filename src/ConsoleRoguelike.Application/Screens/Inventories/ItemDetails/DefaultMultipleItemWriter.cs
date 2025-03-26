using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class DefaultMultipleItemWriter : MultiSelectionDetailsWriter<ItemStack, Item>
{
    public void Write(List<ItemStack> parents, List<Item> children, ref int row, ControlHost controls)
    {
        List<Item> items = ItemSelectionUtils.GetItemsFromSelection(parents, children);

        int itemCount = items.Count;
        float totalWeight = items.Sum(x => x.Weight);
        int totalValue = items.Sum(x => x.Value);

        ListDetailsWriterUtils.CreateDefaultLabel($"{itemCount} Items selected", new Point(1, row++), Color.AnsiWhite, controls);
        row++;
        ListDetailsWriterUtils.CreateCompoundLabel($"Weight :", Color.AnsiWhite, $"{totalWeight}kg", Color.AnsiWhite, new Point(1, row++), controls);
        ListDetailsWriterUtils.CreateCompoundLabel($"Value :", Color.AnsiWhite, $"${totalValue}", Color.AnsiYellowBright, new Point(1, row++), controls);

        row++;
    }
}