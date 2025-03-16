using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public static class ItemDetailsWriterUtils
{
    public static Label CreateLabel(string displayText, Point position, Color color, ControlHost controls)
    {
        Label label = new Label(46);
        label.Alignment = HorizontalAlignment.Center;
        label.FocusOnMouseClick = false;
        label.IsVisible = true;
        label.DisplayText = displayText;
        label.Position = position;
        label.TextColor = color;
        if (controls is not null)
            controls.Add(label);
        return label;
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