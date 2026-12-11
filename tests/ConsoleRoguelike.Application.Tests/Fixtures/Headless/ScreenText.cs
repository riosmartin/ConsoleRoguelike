using SadConsole.UI;
using SadConsole.UI.Controls;
using ConsoleRoguelike.Application.Shared;

namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// Reads what a screen shows: the printed text of every visible surface below it and the text of every visible control
/// (labels, coloured labels, buttons, progress bars, including the ones inside panels). Glyphs outside printable ASCII (borders, fills, map tiles)
/// become spaces, lines are trimmed, and lines without any letter or digit are skipped.
/// </summary>
public static class ScreenText
{
    public static List<string> Lines(IScreenObject root)
    {
        List<string> lines = new List<string>();
        Collect(root, lines);
        return lines;
    }

    public static string All(IScreenObject root)
    {
        return string.Join("\n", Lines(root));
    }

    private static void Collect(IScreenObject screenObject, List<string> lines)
    {
        if (!screenObject.IsVisible)
            return;

        if (screenObject is IScreenSurface surface)
        {
            for (int y = 0; y < surface.Surface.Height; y++)
            {
                AddLine(lines, surface.Surface.GetString(0, y, surface.Surface.Width));
            }
        }

        foreach (ControlHost controls in screenObject.SadComponents.OfType<ControlHost>())
        {
            foreach (ControlBase control in controls.Where(x => x.IsVisible))
            {
                CollectControl(control, lines);
            }
        }

        foreach (IScreenObject child in screenObject.Children)
        {
            Collect(child, lines);
        }
    }

    private static void CollectControl(ControlBase control, List<string> lines)
    {
        AddLine(lines, GetControlText(control));

        if (control is IContainer container)
        {
            for (int i = 0; i < container.Count; i++)
            {
                if (container[i].IsVisible)
                    CollectControl(container[i], lines);
            }
        }
    }

    private static string GetControlText(ControlBase control)
    {
        return control switch
        {
            Label label => label.DisplayText,
            ColoredLabel coloredLabel => coloredLabel.DisplayText?.String,
            ButtonBase button => button.Text,
            ProgressBar progressBar => progressBar.DisplayText,
            _ => null,
        };
    }

    private static void AddLine(List<string> lines, string text)
    {
        if (text is null)
            return;

        string printable = new string(text.Select(x => x >= 32 && x <= 126 ? x : ' ').ToArray()).Trim();
        if (printable.Any(char.IsLetterOrDigit))
            lines.Add(printable);
    }
}
