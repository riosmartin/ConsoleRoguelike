using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Application.Screens.Stealing;

public class StealingFooter : ListFooter<ItemStack>
{
    private Character _stealer;
    private Stealable _target;

    public void SetActors(Character stealer, Stealable target)
    {
        _stealer = stealer;
        _target = target;
    }

    private ColoredString CreateFooterString(List<ItemStack> data)
    {
        string text = GameTexts.Instance.Get("ui-steal-footer", ("stealing", GameTexts.Instance.FormatDecimal(_stealer.GetStat(CharacterStat.Stealing), "0.##")), ("detection", _target.StealthDetection));
        return StringParsing.Parse($"{text}");
    }

    public void Draw(ScreenSurface contents, List<ItemStack> data)
    {
        ColoredString footerText = CreateFooterString(data);
        contents.Print(contents.Width / 2 - footerText.Length / 2, contents.Height - 1, footerText);
    }
}