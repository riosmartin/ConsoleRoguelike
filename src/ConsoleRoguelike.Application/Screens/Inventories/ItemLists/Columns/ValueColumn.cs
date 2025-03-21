using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class ValueColumn : ListColumn<ItemStack, Item>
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

    public ColoredString GetParentContent(ItemStack parent)
    {
        return _parser.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${parent.Value}", Width)}");
    }

    public ColoredString GetChildContent(Item child, bool shortVersion)
    {
        return _parser.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${child.Value}", Width)}");
    }
}