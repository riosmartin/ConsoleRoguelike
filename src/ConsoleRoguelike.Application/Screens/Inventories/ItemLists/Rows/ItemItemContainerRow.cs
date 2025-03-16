using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Rows;

public class ItemItemContainerRow : ItemContainerRow
{
    public Item Item { get; private set; }
    public bool IsSelected { get; private set; }
    public ItemItemContainerRow(Item item)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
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
        return new List<Item>() { Item };
    }
}