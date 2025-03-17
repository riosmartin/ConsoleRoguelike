using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Rows;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public interface ItemListColumn
{
    public int Width { get; }
    public ColoredString GetHeader();
    public ColoredString GetItemContent(Item item, bool shortVersion);
    public ColoredString GetStackContent(ItemStack itemStack);
}