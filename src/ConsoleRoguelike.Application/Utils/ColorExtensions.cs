namespace ConsoleRoguelike.Application.Utils;

public static class ColorExtensions
{
    public static Color DetailsActionColor => Color.AnsiCyanBright;
    public static Color DetailsTitleColor => Color.AnsiWhiteBright;
    public static Color InvertColor(this Color color)
    {
        return new Color((byte)(255 - color.R), (byte)(255 - color.G), (byte)(255 - color.B));
    }

    public static string GetColorString(this Color color)
    {
        return $"{color.R},{color.G},{color.B}";
    }
}