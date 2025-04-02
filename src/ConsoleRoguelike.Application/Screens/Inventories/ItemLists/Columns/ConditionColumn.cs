using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class ConditionColumn : ListColumn<ItemStack, Item>
{
    private readonly IParser _parser;
    public int Width { get; }

    public ConditionColumn(int width)
    {
        Width = width;
        _parser = new Default();
    }

    public ColoredString GetHeader()
    {
        return _parser.Parse(StringAlignment.Center("Cond.", Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        if (parent.AverageMaxCondition == 0)
        {
            return _parser.Parse($"{StringAlignment.Center("N/A", Width)}");
        }

        string conditionValue = $"{parent.AverageCurrentCondition}/{parent.AverageMaxCondition}";
        return _parser.Parse($"[c:r f:{ItemPresentationUtils.ColorFromCondition(parent.AverageCurrentCondition).GetColorString()}]{StringAlignment.Center(conditionValue, Width)}[c:u]");
    }

    public ColoredString GetChildContent(Item child)
    {
        if (child.Condition.MaxValue == 0)
        {
            return _parser.Parse($"{StringAlignment.Center("N/A", Width)}");
        }

        string conditionValue = $"{child.Condition.CurrentValue}/{child.Condition.MaxValue}";
        return _parser.Parse($"[c:r f:{ItemPresentationUtils.ColorFromCondition(child.Condition.CurrentValue).GetColorString()}]{StringAlignment.Center(conditionValue, Width)}[c:u]");
    }
}