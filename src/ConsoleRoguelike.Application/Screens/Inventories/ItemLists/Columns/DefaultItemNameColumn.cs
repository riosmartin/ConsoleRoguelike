using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Rows;
using ConsoleRoguelike.Application.Utils;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class DefaultItemNameColumn : ItemListColumn
{
    private readonly IParser _parser;
    public int Width { get; }

    public DefaultItemNameColumn(int width)
    {
        Width = width;
        _parser = new Default();
    }

    public ColoredString GetHeader()
    {
        return _parser.Parse(StringAlignment.Center("Item", Width));
    }

    public ColoredString GetItemRowContent(ItemItemContainerRow itemRow)
    {
        return new ColoredString();
    }

    public ColoredString GetStackRowContent(ItemStackItemContainerRow stackRow)
    {
        return new ColoredString();
    }
}