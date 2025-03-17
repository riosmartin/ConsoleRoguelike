namespace ConsoleRoguelike.Application.Utils;

public static class ColorExtensions
{
    public static Color ItemDetailsActionColor => Color.AnsiCyanBright;
    public static Color InvertColor(this Color color)
    {
        return new Color((byte)(255 - color.R ), (byte)(255 - color.G), (byte)(255 - color.B));
    }
}