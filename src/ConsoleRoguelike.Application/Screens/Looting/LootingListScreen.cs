using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Looting;

public class LootingListScreen : ItemListScreen
{
    public LootingListScreen(int width,
                             int height,
                             PlayerCharacter hero) : base(GameTexts.Instance.Get("ui-loot-title"), width, height, CreateColumns(hero), CreateFooter(hero))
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

    private static ListFooter<ItemStack> CreateFooter(PlayerCharacter hero)
    {
        return new InventoryFooter(hero);
    }
}