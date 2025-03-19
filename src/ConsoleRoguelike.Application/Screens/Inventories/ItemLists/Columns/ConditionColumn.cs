using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class ConditionColumn : ItemListColumn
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

    public ColoredString GetItemContent(Item item, bool shortVersion)
    {
        if (item.Condition.MaxValue == 0)
        {
            return _parser.Parse($"{StringAlignment.Center("N/A", Width)}");
        }

        string conditionValue = $"{item.Condition.CurrentValue}/{item.Condition.MaxValue}";
        return _parser.Parse($"[c:r f:{ConditionUtils.ColorNameFromCondition(item.Condition.CurrentValue)}]{StringAlignment.Center(conditionValue, Width)}[c:u]");
    }

    public ColoredString GetStackContent(ItemStack itemStack)
    {
        if (itemStack.AverageMaxCondition == 0)
        {
            return _parser.Parse($"{StringAlignment.Center("N/A", Width)}");
        }

        string conditionValue = $"{itemStack.AverageCurrentCondition}/{itemStack.AverageMaxCondition}";
        return _parser.Parse($"[c:r f:{ConditionUtils.ColorNameFromCondition(itemStack.AverageCurrentCondition)}]{StringAlignment.Center(conditionValue, Width)}[c:u]");
    }
}