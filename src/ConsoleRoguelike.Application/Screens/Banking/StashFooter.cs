using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Screens.Banking;

public class StashFooter : ListFooter<ItemStack>
{
    private readonly PlayerCharacter _hero;
    private BankVault _vault;

    public StashFooter(PlayerCharacter hero)
    {
        _hero = hero ?? throw new ArgumentNullException(nameof(hero));
    }

    public void SetVault(BankVault vault)
    {
        _vault = vault;
    }

    private ColoredString CreateFooterString()
    {
        string text = GameTexts.Instance.Get("ui-stash-footer", ("heroGold", _hero.Gold), ("traderGold", _vault.Gold));

        return StringParsing.Parse(text);
    }

    public void Draw(ScreenSurface contents, List<ItemStack> data)
    {
        ColoredString footerText = CreateFooterString();
        contents.Print(contents.Width / 2 - footerText.Length / 2, contents.Height - 1, footerText);
    }
}
