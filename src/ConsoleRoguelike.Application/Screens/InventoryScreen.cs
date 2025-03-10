using ConsoleRoguelike.Application.Screens.Components;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens;

public class InventoryScreen : ScreenSurface
{
    private readonly ListBox _items;
    public InventoryScreen(int screenWidth, int screenHeight) : base(screenWidth, screenHeight)
    {
        UseMouse = true;
        ControlHost controls = new();
        SadComponents.Add(controls);
        ListBoxItemTheme theme = new ListBoxItemTheme();
        theme.Selected = new ColoredGlyph(Color.Black, Color.White);
        theme.MouseOver = new ColoredGlyph(Color.Black, Color.White);
        theme.MouseOver = new ColoredGlyph(Color.Black, Color.White);
        _items = new ListBox(screenWidth, screenHeight, theme);
        _items.Items.Add(new ItemRow(new ShortSword()));
        _items.Items.Add("Probando");
        _items.Items.Add("Filas");
        controls.Add(_items);
    }

    private string CreateItemString(Item item)
    {
        string conditionValue = $"{item.Condition.CurrentValue}/{item.Condition.MaxValue}";
        int conditionRatio = item.Condition.CurrentValue / item.Condition.MaxValue;
        string backgroundColor = ColorFromCondition(item.Condition.CurrentValue);
        int conditionMarginWidth = 10 - conditionValue.Length;
        int filledGlyphCount = conditionRatio * 10;
        for (int i = 0; i < conditionMarginWidth / 2; i++)
        {
            // Building this on my own is so fucking annoying.
            // We should find each side margin, prepend and append those to the text.

            //For the bar, we can multiply the ratio by the bar size (10 in this case)
            //And add that amount of background colors. Then the remnant should be added as 'empty' bar glyphs.
            // In order to avoid layering, we might also change the background color of the later glyphs.
            // Because it seems to have some layering implemented.

            //We can also just put the text in order to avoid quilombo and have a fucking working inventory.
        }

        string consumedBarString = "";

        string 

        string str = $"[c:r f:ansiwhite] [c:r b:{backgroundColor}] {conditionValue} [c:u] [c:r b:transparent] {consumedBarString}";
        return "";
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