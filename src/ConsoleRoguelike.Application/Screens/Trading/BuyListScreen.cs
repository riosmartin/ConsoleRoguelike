using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyListScreen : ListScreen<ItemStack, Item>
{
    private readonly BuyPriceColumn _buyPriceColumn;

    public BuyListScreen(int width,
                          int height,
                          Hero hero,
                          ListFooter<ItemStack, Item> footer) : base("BUY", width, height, CreateColumns(hero), new ListOptions(true), footer)
    {
        _buyPriceColumn = (BuyPriceColumn)_columns.Single(x => x is BuyPriceColumn);
    }

    public void SetSeller(Trader seller)
    {
        _buyPriceColumn.SetSeller(seller);
        SetItems(seller.GetItems());
    }

    private static List<ListColumn<ItemStack, Item>> CreateColumns(Hero hero)
    {
        return new List<ListColumn<ItemStack, Item>>()
        {
            new InventoryItemNameColumn(53, hero),
            new WeightColumn(10),
            new ConditionColumn(10),
            new ValueColumn(10),
            new BuyPriceColumn(10, hero)
        };
    }

    private void SetItems(List<Item> items)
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