using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Rows;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class InventoryListScreen : ListScreen<ItemStack, Item>
{
    public delegate void ItemsSelectedUpdatedNotification(List<ItemStack> itemStacks);
    public event ItemsSelectedUpdatedNotification OnSelectedItemsUpdated;

    public InventoryListScreen(string title, 
                               int width, 
                               int height, 
                               List<ListColumn<ItemStack, Item>> columns, 
                               ListFooter footer = null) : base(title, width, height, columns, new ListOptions(true), footer)
    {
        OnSelectedRowsUpdated += OnListSelectedRowsUpdated;
    }

    private void OnListSelectedRowsUpdated(List<ItemStack> selectedParents, List<Item> selectedChildren)
    {

        OnSelectedItemsUpdated.Invoke();
    }

    public void SetItems(List<Item> items)
    {
        List<ItemStack> itemStacks = CreateItemStacks(items);
        List<Tuple<ItemStack, List<Item>>> data = new List<Tuple<ItemStack, List<Item>>>();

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

    public List<Item> GetSelectedItems()
    {
        List<Item> selectedItems = new List<Item>();
        
        foreach (ItemContainerRow row in _rows)
        {
            if (row.IsSelected)
                selectedItems.AddRange(row.GetItems());
        }
        return selectedItems.Distinct().ToList();
    }
}