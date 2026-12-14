using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class ConditionColumn : ListColumn<ItemStack, Item>
{
    public int Width { get; }

    public ConditionColumn(int width)
    {
        Width = width;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center(GameTexts.Instance.Get("ui-column-condition"), Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        if (parent.AverageMaxCondition == 0)
        {
            return StringParsing.Parse($"{StringAlignment.Center(GameTexts.Instance.Get("ui-not-applicable"), Width)}");
        }

        string conditionValue = $"{parent.AverageCurrentCondition}/{parent.AverageMaxCondition}";
        return StringParsing.Parse($"[c:r f:{ItemPresentationUtils.ColorFromCondition(parent.AverageCurrentCondition).GetColorString()}]{StringAlignment.Center(conditionValue, Width)}[c:u]");
    }

    public ColoredString GetChildContent(Item child)
    {
        if (child.Condition.MaxValue == 0)
        {
            return StringParsing.Parse($"{StringAlignment.Center(GameTexts.Instance.Get("ui-not-applicable"), Width)}");
        }

        string conditionValue = $"{child.Condition.CurrentValue}/{child.Condition.MaxValue}";
        return StringParsing.Parse($"[c:r f:{ItemPresentationUtils.ColorFromCondition(child.Condition.CurrentValue).GetColorString()}]{StringAlignment.Center(conditionValue, Width)}[c:u]");
    }
}