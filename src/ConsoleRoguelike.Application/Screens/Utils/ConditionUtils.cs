namespace ConsoleRoguelike.Application.Screens.Utils;

public static class ConditionUtils
{
    public static Color ColorFromCondition(int conditionPercentage)
    {
        if (conditionPercentage > 75)
            return Color.AnsiGreenBright;

        if (conditionPercentage > 50)
            return Color.AnsiYellowBright;

        if (conditionPercentage > 25)
            return Color.Orange;

        return Color.AnsiRedBright;
    }

    public static string ColorNameFromCondition(int conditionPercentage)
    {
        if (conditionPercentage > 75)
            return "AnsiGreenBright";

        if (conditionPercentage > 50)
            return "AnsiYellowBright";

        if (conditionPercentage > 25)
            return "Orange";

        return "AnsiRedBright";
    }
}