using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class ValueColumn : ListColumn<ItemStack, Item>
{
    public int Width { get; }

    public ValueColumn(int width)
    {
        Width = width;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center(GameTexts.Instance.Get("ui-column-value"), Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        return StringParsing.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${parent.Value}", Width)}");
    }

    public ColoredString GetChildContent(Item child)
    {
        return StringParsing.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${child.Value}", Width)}");
    }
}