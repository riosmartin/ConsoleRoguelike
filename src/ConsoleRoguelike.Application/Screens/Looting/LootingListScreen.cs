using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Looting;

public class LootingListScreen : ListScreen<ItemStack, Item>
{
    public LootingListScreen(int width,
                             int height,
                             PlayerCharacter hero) : base(GameTexts.Instance.Get("ui-loot-title"), width, height, CreateColumns(hero), new ListOptions(true, false), CreateFooter(hero))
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

    public void SetItems(List<Item> items)
    {
        List<ItemStack> itemStacks = CreateItemStacks(items);
        SetData(itemStacks);
    }

    private List<ItemStack> CreateItemStacks(List<Item> items)
    {
        List<ItemStack> itemStacks = new List<ItemStack>();
        foreach (Item item in items)
        {
            ItemStack itemStack = itemStacks.SingleOrDefault(x => x.BaseItemType == item.GetType());
            if (itemStack is null)
            {
                itemStack = new ItemStack(item);
                itemStacks.Add(itemStack);
            }
            else
            {
                itemStack.AddItem(item);
            }
        }
        return itemStacks;
    }

}