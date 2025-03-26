using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Rows;

public class ItemStackItemContainerRow : ItemContainerRow
{
    public ItemStack ItemStack { get; private set; }
    public bool IsExpanded { get; private set; }
    public bool IsSelected { get; private set; }
    public ItemStackItemContainerRow(ItemStack itemStack, bool open)
    {
        ItemStack = itemStack;
        IsExpanded = open;
    }

    public void Select()
    {
        IsSelected = true;
    }

    public void Unselect()
    {
        IsSelected = false;
    }
    public List<Item> GetItems()
    {
        return new List<Item>(ItemStack.Children);
    }
    public void Expand()
    {
        IsExpanded = true;
    }

    public void Collapse()
    {
        IsExpanded = false;
    }

    public Item First()
    {
        return ItemStack.First();
    }

    public int Count()
    {
        return ItemStack.Count();
    }
}