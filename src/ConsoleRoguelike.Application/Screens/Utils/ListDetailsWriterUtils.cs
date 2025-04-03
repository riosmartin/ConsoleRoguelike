using ConsoleRoguelike.Application.Presentation.Identities.Character.Resources;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.GameRules.Characters;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Utils;

public static class ListDetailsWriterUtils
{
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

    public static void CreateCompoundLabel(string titleText,
                                           Color titleColor,
                                           string bodyText,
                                           Color bodyColor,
                                           Point position,
                                           ControlHost controls)
    {
        CreateLabel($"{titleText}", 23, 1, position, titleColor, HorizontalAlignment.Right, controls);
        CreateLabel($"{bodyText}", 23, 1, position + new Point(23, 0), bodyColor, HorizontalAlignment.Left, controls);
    }

    public static Label CreateDefaultLabel(string displayText, Point position, Color color, ControlHost controls)
    {
        return CreateLabel(displayText, 46, 1, position, color, HorizontalAlignment.Center, controls);
    }

    public static Label CreateDefaultLabel(string displayText, int height, Point position, Color color, ControlHost controls)
    {
        return CreateLabel(displayText, 46, height, position, color, HorizontalAlignment.Center, controls);
    }

    public static Panel CreatePanel(int height, Point position, ControlHost controls)
    {
        Panel panel = new Panel(46, height);
        panel.UseMouse = false;
        panel.Position = position;
        panel.IsVisible = true;

        if (controls is not null)
            controls.Add(panel);
        return panel;
    }

    public static ColoredString CreateResourceCostString(Dictionary<CharacterResource, int> useCost)
    {
        string payTitle = "Pay ";
        ColoredString costMessage = new ColoredString(payTitle, Color.AnsiWhite, Color.Transparent);
        foreach (KeyValuePair<CharacterResource, int> resourceCost in useCost)
        {
            CharacterResourceIdentity resourceIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(resourceCost.Key);
            ColoredString symbolColoredString = new ColoredString(new ColoredGlyphAndEffect
            {
                Glyph = resourceIdentity.Symbol,
                Foreground = resourceIdentity.Color,
                Background = Color.Transparent
            });

            if (costMessage.Length > payTitle.Length)
                costMessage += new ColoredString("+", Color.AnsiWhite, Color.Transparent);

            costMessage += new ColoredString($"{resourceCost.Value}", Color.AnsiWhite, Color.Transparent) + symbolColoredString;
        }

        return costMessage;
    }
}