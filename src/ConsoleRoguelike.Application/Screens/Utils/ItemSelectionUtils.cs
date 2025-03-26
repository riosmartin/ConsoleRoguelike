using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Utils;

public static class ItemSelectionUtils
{
    public static List<Item> GetItemsFromSelection(List<ItemStack> selectedItemStacks, List<Item> selectedItems)
    {
        List<Item> items = new List<Item>();

        foreach (ItemStack itemStack in selectedItemStacks)
        {
            items.AddRange(itemStack.Children);
        }

        foreach (Item item in selectedItems)
        {
            items.Add(item);
        }

        return items.Distinct().ToList();
    }
}