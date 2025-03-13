using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class ItemItemContainerRow : ItemContainerRow
{
    public Item Item { get; private set; }

    public ItemItemContainerRow(Item item)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
    }
}