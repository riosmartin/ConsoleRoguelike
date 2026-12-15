using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Banking;

public class StashListScreen : ItemListScreen
{
    public StashListScreen(string title,
                           int width,
                           int height,
                           PlayerCharacter hero,
                           ListFooter<ItemStack> footer) : base(title, width, height, CreateColumns(hero), footer)
    {

    }

    private static List<ListColumn<ItemStack, Item>> CreateColumns(PlayerCharacter hero)
    {
        return new List<ListColumn<ItemStack, Item>>()
        {
            new InventoryItemNameColumn(42, hero),
            new WeightColumn(10),
            new ConditionColumn(10),
            new QualityColumn(10),
            new ValueColumn(10)
        };
    }
}
