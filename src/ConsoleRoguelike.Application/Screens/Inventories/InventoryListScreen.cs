using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class InventoryListScreen : ListScreen<ItemStack, Item>
{
    public InventoryListScreen(int width, 
                               int height, 
                               Hero hero) : base("INVENTORY", width, height, CreateColumns(hero), new ListOptions(true), CreateFooter(hero))
    {
        
    }

    private static List<ListColumn<ItemStack, Item>> CreateColumns(Hero hero)
    {
        return new List<ListColumn<ItemStack, Item>>()
        {
            new InventoryItemNameColumn(64, hero),
            new WeightColumn(10),
            new ConditionColumn(10),
            new ValueColumn(10)
        };
    }

    private static ListFooter<ItemStack, Item> CreateFooter(Hero hero)
    {
        return new InventoryFooter(hero);
    }

    public void SetItems(List<Item> items)
    {
        List<ItemStack> itemStacks = CreateItemStacks(items);
        ListData<ItemStack, Item> data = new ListData<ItemStack, Item>();

        foreach (ItemStack itemStack in itemStacks)
        {
            data.Add(new Tuple<ItemStack, List<Item>>(itemStack, itemStack.Items));
        }

        SetData(data);
    }

    private static List<ItemStack> CreateItemStacks(List<Item> items)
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