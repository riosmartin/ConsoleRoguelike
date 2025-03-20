using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class TradeFooter : ItemListFooter
{
    private readonly Hero _hero;
    private Trader _trader;
    public TradeFooter(Hero hero)
    {
        _hero = hero ?? throw new ArgumentNullException(nameof(hero));
    }

    public void SetTrader(Trader trader)
    {
        _trader = trader;
    }

    public void Draw(ScreenSurface contents, List<Item> items)
    {
        ColoredString footerText = CreateFooterString(items);
        contents.Print(contents.Width / 2 - footerText.Length / 2, contents.Height - 1, footerText);
    }

    private ColoredString CreateFooterString(List<Item> items)
    {
        float totalWeight = items.Sum(x => x.Weight);
        int itemCount = items.Count;

        string text = $"< Your Gold : [c:r f:AnsiYellowBright]${_hero.Gold}[c:u] - Trader's Gold : [c:r f:AnsiYellowBright]${_trader.Gold}[c:u] >";

        IParser parser = new Default();
        return parser.Parse($"{text}");
    }
}