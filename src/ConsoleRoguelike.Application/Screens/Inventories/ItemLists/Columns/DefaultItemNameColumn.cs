using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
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

    public ColoredString GetItemContent(Item item, bool shortVersion)
    {
        return _parser.Parse($"{StringAlignment.Left($"{item.GetType().Name}", Width - (shortVersion ? 2 : 0))}");
    }

    public ColoredString GetStackContent(ItemStack itemStack)
    {
        return _parser.Parse($"{StringAlignment.Left($"{itemStack.Count()} {itemStack.Name}{(itemStack.Count() > 1 ? "s" : "")}", Width)}");
    }
}