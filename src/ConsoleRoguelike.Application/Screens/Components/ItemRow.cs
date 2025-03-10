using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Components;

public class ItemRow : CompositeControl
{
    private static readonly int _conditionBarWidth = 8;
    private static readonly int _descriptionWidth = 123 - _conditionBarWidth;
    public ItemRow (Item item) : base(123, 1)
    {
        string conditionString = $"{item.Condition.CurrentValue}/{item.Condition.MaxValue}";
        int conditionRatio = item.Condition.CurrentValue / item.Condition.MaxValue;

        Point barPosition = new Point(0, 0);
        ProgressBar conditionBar = new ProgressBar(_conditionBarWidth, 1, HorizontalAlignment.Left);

        conditionBar.BackgroundGlyph = 177;
        conditionBar.BarGlyph = 219;
        conditionBar.BarColor = ColorFromCondition(conditionRatio);
        conditionBar.Position = barPosition;
        conditionBar.DisplayText = conditionString;
        conditionBar.CanFocus = false;
        conditionBar.FocusOnMouseClick = false;
    }

    public override void UpdateAndRedraw(TimeSpan time)
    {
        throw new NotImplementedException();
    }

    private static Color ColorFromCondition(int conditionPercentage)
    {
        if (conditionPercentage > 75)
            return Color.AnsiGreen;

        if (conditionPercentage > 50)
            return Color.AnsiYellowBright;

        if (conditionPercentage > 25)
            return Color.AnsiYellow;

            return Color.AnsiRed;
    }

}