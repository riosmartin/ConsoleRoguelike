using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Utils;

public static class ColorExtensions
{
    private const byte ExploredAlpha = 128;

    public static Color DetailsActionColor => Color.AnsiCyanBright;
    public static Color DetailsTitleColor => Color.AnsiWhiteBright;
    public static Color InvertColor(this Color color)
    {
        return new Color((byte)(255 - color.R), (byte)(255 - color.G), (byte)(255 - color.B));
    }

    /// <summary>
    /// Color of a glyph in a tile that was seen but isn't in sight anymore (50% alpha).
    /// Its cell needs an opaque background: over a transparent one, SadConsole applies the alpha
    /// again each time it composes a surface, and the glyph is almost black.
    /// </summary>
    public static Color GetExploredColor(this Color color)
    {
        return color.SetAlpha(ExploredAlpha);
    }

    public static string GetColorString(this Color color)
    {
        return $"{color.R},{color.G},{color.B}";
    }

    public static Color GetItemRarityColor(ItemRarity itemRarity)
    {
        return itemRarity switch
        {
            ItemRarity.Common => Color.AnsiWhiteBright,
            ItemRarity.Uncommon => Color.AnsiGreenBright,
            ItemRarity.Rare => Color.AnsiBlueBright,
            ItemRarity.Epic => Color.AnsiMagentaBright,
            ItemRarity.Unique => Color.Orange,
            _ => throw new Exception("Unidentified ItemRarity"),
        };
    }
}