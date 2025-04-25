using ConsoleRoguelike.GameRules.Items;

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