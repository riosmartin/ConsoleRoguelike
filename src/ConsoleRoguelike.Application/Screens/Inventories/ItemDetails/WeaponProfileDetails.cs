using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Combat;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

internal static class WeaponProfileDetails
{
    public static void Write(WeaponCombatProfile profile, ref int row, ControlHost controls)
    {
        var bonuses = new (string Key, float Value)[]
        {
            ("ui-weapon-accuracy", profile.Accuracy),
            ("ui-weapon-critical-chance", profile.CriticalChance),
            ("ui-weapon-critical-damage", profile.CriticalDamage),
            ("ui-weapon-penetration", profile.Penetration),
            ("ui-weapon-bleed", profile.Bleed),
            ("ui-weapon-stun", profile.Stun),
            ("ui-weapon-stagger", profile.Stagger),
            ("ui-weapon-hamstring", profile.Hamstring)
        };
        ColoredString line = new();
        foreach (var bonus in bonuses.Where(x => x.Value != 0))
        {
            string value = GameTexts.Instance.FormatDecimal(bonus.Value, "+0.##;-0.##;0");
            ColoredString text = new(GameTexts.Instance.Get(bonus.Key, ("value", value)),
                bonus.Value > 0 ? Color.AnsiGreenBright : Color.AnsiRedBright, Color.Transparent);
            if (line.Length > 0 && line.Length + 3 + text.Length > ListDetailsWriterUtils.DefaultLabelWidth)
            {
                ListDetailsWriterUtils.CreateDefaultColoredLabel(line, new Point(1, row++), HorizontalAlignment.Center, controls);
                line = new ColoredString();
            }
            if (line.Length > 0)
                line += " | ";
            line += text;
        }
        if (line.Length > 0)
            ListDetailsWriterUtils.CreateDefaultColoredLabel(line, new Point(1, row++), HorizontalAlignment.Center, controls);
    }
}
