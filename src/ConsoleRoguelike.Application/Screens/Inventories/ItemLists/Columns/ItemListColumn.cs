using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Rows;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public interface ItemListColumn
{
    public int Width { get; }
    public ColoredString GetHeader();
    public ColoredString GetItemRowContent(ItemItemContainerRow itemRow);
    public ColoredString GetStackRowContent(ItemStackItemContainerRow stackRow);
}