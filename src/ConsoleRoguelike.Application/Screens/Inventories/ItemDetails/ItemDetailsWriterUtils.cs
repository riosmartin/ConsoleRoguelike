using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public static class ItemDetailsWriterUtils
{
    public static Label CreateLabel(string displayText, 
                                    int length, 
                                    Point position, 
                                    Color color, 
                                    HorizontalAlignment alignment, 
                                    ControlHost controls)
    {
        Label label = new Label(length);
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
        CreateLabel($"{titleText} :", 23, position, titleColor, HorizontalAlignment.Right, controls);
        CreateLabel($" {bodyText}", 23, position + new Point(23, 0), bodyColor, HorizontalAlignment.Left, controls);
    }

    public static Label CreateDefaultLabel(string displayText, Point position, Color color, ControlHost controls)
    {
        return CreateLabel(displayText, 46, position, color, HorizontalAlignment.Center, controls);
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
}