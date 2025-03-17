using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Rows;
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
        string conditionValue = $"{item.Condition.CurrentValue}/{item.Condition.MaxValue}";
        return _parser.Parse($"[c:r f:{ColorFromCondition(item.Condition.CurrentValue)}]{StringAlignment.Center(conditionValue, Width)}[c:u]");
    }

    public ColoredString GetStackContent(ItemStack itemStack)
    {
        string conditionValue = $"{itemStack.AverageCondition}/{itemStack.MaxCondition}";
        return _parser.Parse($"[c:r f:{ColorFromCondition(itemStack.AverageCondition)}]{StringAlignment.Center(conditionValue, Width)}[c:u]");
    }

    private static string ColorFromCondition(int conditionPercentage)
    {
        if (conditionPercentage > 75)
            return "ansigreen";

        if (conditionPercentage > 50)
            return "ansiyellowbright";

        if (conditionPercentage > 25)
            return "ansiyellow";

        return "ansired";
    }
}