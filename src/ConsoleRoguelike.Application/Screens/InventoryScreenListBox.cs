using ConsoleRoguelike.Application.Screens.Components;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens;

public class InventoryScreenListBox : ScreenSurface
{
    private readonly ListBox _items;
    public InventoryScreenListBox(int screenWidth, int screenHeight) : base(screenWidth, screenHeight)
    {
        UseMouse = true;
        ControlHost controls = new();
        SadComponents.Add(controls);
        ListBoxItemTheme theme = new ListBoxItemTheme();
        theme.Selected = new ColoredGlyph(Color.Black, Color.White);
        theme.MouseOver = new ColoredGlyph(Color.Black, Color.White);
        theme.MouseOver = new ColoredGlyph(Color.Black, Color.White);
        _items = new ListBox(screenWidth, screenHeight, theme);
        controls.Add(_items);
    }

    public void LoadItems(IEnumerable<Item> items)
    {
        _items.Items.Clear();
        foreach (Item item in items)
        {
            _items.Items.Add(CreateItemString(item));
        }
    }

    private ColoredString CreateItemString(Item item)
    {
        string conditionValue = $"{item.Condition.CurrentValue}/{item.Condition.MaxValue}";
        int conditionRatio = item.Condition.CurrentValue / item.Condition.MaxValue;
        string itemName = $"{string.Format("{0, -113}", item.GetType().Name)}";
        string conditionString = $"[c:r f:{ColorFromCondition(item.Condition.CurrentValue)}]{StringAlignment.Center(conditionValue, 10)}[c:u]";
        IParser parser = new Default();
        
        return parser.Parse($"{itemName}{conditionString}");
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