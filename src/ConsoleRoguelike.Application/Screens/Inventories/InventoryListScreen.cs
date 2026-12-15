using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class InventoryListScreen : ItemListScreen
{
    public InventoryListScreen(int width, 
                               int height,
                               ListFooter<ItemStack> footer,
                               PlayerCharacter hero) : base(GameTexts.Instance.Get("ui-inventory-title"), width, height, CreateColumns(hero), footer)
    {
        
    }

    private static List<ListColumn<ItemStack, Item>> CreateColumns(PlayerCharacter hero)
    {
        return new List<ListColumn<ItemStack, Item>>()
        {
            new InventoryItemNameColumn(53, hero),
            new WeightColumn(10),
            new ConditionColumn(10),
            new QualityColumn(10),
            new ValueColumn(10)
        };
    }
}