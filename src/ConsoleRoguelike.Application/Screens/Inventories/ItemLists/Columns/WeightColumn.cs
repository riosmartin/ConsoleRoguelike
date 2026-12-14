using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class WeightColumn : ListColumn<ItemStack, Item>
{
    public int Width { get; }

    public WeightColumn(int width)
    {
        Width = width;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center(GameTexts.Instance.Get("ui-column-weight"), Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        return StringParsing.Parse($"{StringAlignment.Center($"{GameTexts.Instance.FormatDecimal(parent.Weight, "0.00")}kg", Width)}");
    }

    public ColoredString GetChildContent(Item child)
    {
        return StringParsing.Parse($"{StringAlignment.Center($"{GameTexts.Instance.FormatDecimal(child.Weight, "0.00")}kg", Width)}");
    }
}