using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class SellListScreen : ListScreen<ItemStack, Item>
{
    private readonly SellPriceColumn _sellPriceColumn;

    public SellListScreen(int width,
                          int height,
                          Hero hero,
                          ListFooter<ItemStack, Item> footer) : base("SELL", width, height, CreateColumns(hero), new ListOptions(true), footer)
    {
        _sellPriceColumn = (SellPriceColumn)_columns.Single(x => x is SellPriceColumn);
    }

    public void SetBuyer(Trader buyer)
    {
        _sellPriceColumn.SetBuyer(buyer);
    }

    private static List<ListColumn<ItemStack, Item>> CreateColumns(Hero hero)
    {
        return new List<ListColumn<ItemStack, Item>>()
        {
            new InventoryItemNameColumn(53, hero),
            new WeightColumn(10),
            new ConditionColumn(10),
            new ValueColumn(10),
            new SellPriceColumn(10, hero)
        };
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