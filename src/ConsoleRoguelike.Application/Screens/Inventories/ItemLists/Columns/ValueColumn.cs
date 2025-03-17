using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class ValueColumn : ItemListColumn
{
    private readonly IParser _parser;
    public int Width { get; }

    public ValueColumn(int width)
    {
        Width = width;
        _parser = new Default();
    }

    public ColoredString GetHeader()
    {
        return _parser.Parse(StringAlignment.Center("Value", Width));
    }

    public ColoredString GetItemContent(Item item, bool shortVersion)
    {
        return _parser.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${item.Value}", Width)}");
    }

    public ColoredString GetStackContent(ItemStack itemStack)
    {
        return _parser.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${itemStack.Value}", Width)}");
    }
}