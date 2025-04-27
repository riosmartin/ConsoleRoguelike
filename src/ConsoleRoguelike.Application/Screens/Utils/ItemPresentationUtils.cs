namespace ConsoleRoguelike.Application.Screens.Utils;

public static class ItemPresentationUtils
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

    public static Color ColorFromQuality(int quality)
    {
        if (quality > 75)
            return Color.AnsiGreenBright;

        if (quality > 50)
            return Color.AnsiYellowBright;

        if (quality > 25)
            return Color.Orange;

        return Color.AnsiRedBright;
    }

    public static string GetStealChanceString(float stealChance)
    {
        if (stealChance < 0.01f)
            return "<1%";
        return $"{(int)(stealChance*100)}%";
    }

}