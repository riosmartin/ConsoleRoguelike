using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Trades;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class TradeFooter : ListFooter<ItemStack>
{
    private readonly PlayerCharacter _hero;
    private Trader _trader;
    public TradeFooter(PlayerCharacter hero)
    {
        _hero = hero ?? throw new ArgumentNullException(nameof(hero));
    }

    public void SetTrader(Trader trader)
    {
        _trader = trader;
    }


    private ColoredString CreateFooterString(List<ItemStack> data)
    {
        float totalWeight = data.Sum(x => x.Weight);
        string text = GameTexts.Instance.Get("ui-trade-footer", ("heroGold", _hero.Gold), ("traderGold", _trader.Gold));

        return StringParsing.Parse($"{text}");
    }

    public void Draw(ScreenSurface contents, List<ItemStack> data)
    {
        ColoredString footerText = CreateFooterString(data);
        contents.Print(contents.Width / 2 - footerText.Length / 2, contents.Height - 1, footerText);
    }
}