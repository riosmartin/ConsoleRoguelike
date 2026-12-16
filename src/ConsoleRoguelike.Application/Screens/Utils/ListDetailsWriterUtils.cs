using ConsoleRoguelike.Application.Presentation.Identities.Misc;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using SadConsole.UI;
using SadConsole.UI.Controls;
using ConsoleRoguelike.Application.Shared;

namespace ConsoleRoguelike.Application.Screens.Utils;

public static class ListDetailsWriterUtils
{
    public const int DefaultLabelWidth = 46;

    public static Label CreateLabel(string displayText,
                                    int length,
                                    int height,
                                    Point position,
                                    Color color,
                                    HorizontalAlignment alignment,
                                    ControlHost controls)
    {
        Label label = new Label(length);
        label.Resize(label.Width, height);
        label.Alignment = alignment;
        label.FocusOnMouseClick = false;
        label.IsVisible = true;
        label.DisplayText = displayText;
        label.Position = position;
        label.TextColor = color;
        
        if (controls is not null)
            controls.Add(label);
        return label;
    }

    public static ColoredLabel CreateLabel(ColoredString displayText,
                                           int length,
                                           int height,
                                           Point position,
                                           HorizontalAlignment alignment,
                                           ControlHost controls)
    {
        ColoredLabel label = new ColoredLabel(length);
        label.Resize(label.Width, height);
        label.Alignment = alignment;
        label.FocusOnMouseClick = false;
        label.IsVisible = true;
        label.DisplayText = displayText;
        label.Position = position;

        if (controls is not null)
            controls.Add(label);
        return label;
    }

    public static void CreateCompoundLabel(string titleText,
                                           Color titleColor,
                                           string bodyText,
                                           Color bodyColor,
                                           Point position,
                                           ControlHost controls)
    {
        CreateLabel($"{titleText}", 24, 1, position, titleColor, HorizontalAlignment.Right, controls);
        CreateLabel($"{bodyText}", 23, 1, position + new Point(24, 0), bodyColor, HorizontalAlignment.Left, controls);
    }

    public static ColoredLabel CreateDefaultLabel(string displayText, Point position, Color color, ControlHost controls)
    {
        return CreateLabel(new ColoredString(displayText, color, Color.Transparent), DefaultLabelWidth, 1, position, HorizontalAlignment.Center, controls);
    }

    public static ColoredLabel CreateDefaultColoredLabel(ColoredString displayText, Point position, HorizontalAlignment alignment, ControlHost controls)
    {
        return CreateLabel(displayText, DefaultLabelWidth, 1, position, alignment, controls);
    }

    public static Label CreateDefaultLabel(string displayText, int height, Point position, Color color, ControlHost controls)
    {
        return CreateLabel(displayText, DefaultLabelWidth, height, position, color, HorizontalAlignment.Center, controls);
    }

    public static Panel CreatePanel(int height, Point position, ControlHost controls)
    {
        Panel panel = new Panel(DefaultLabelWidth, height);
        panel.UseMouse = false;
        panel.Position = position;
        panel.IsVisible = true;

        if (controls is not null)
            controls.Add(panel);
        return panel;
    }

    /// <summary>
    /// What an action costs: the turn's symbol first when it consumes the turn, then the amount of every resource.
    /// </summary>
    public static ColoredString CreateResourceCostString(Dictionary<CharacterResource, int> useCost, bool consumesTurn)
    {
        List<string> costParts = new List<string>();
        if (consumesTurn)
            costParts.Add(GameIdentities.Instance.MiscIdentityProvider.Get(MiscElement.Turn).GetColoredSymbolString());

        costParts.AddRange(useCost.Select(x => $"{x.Value}{GameIdentities.Instance.CharacterResourceIdentityProvider.Get(x.Key).GetColoredSymbolString()}"));
        string costs = string.Join(StringParsing.SetColor(Color.AnsiWhiteBright, "+"), costParts);

        return StringParsing.Parse(StringParsing.SetColor(Color.AnsiWhite, GameTexts.Instance.Get("ui-cost", ("cost", costs))));
    }
}
