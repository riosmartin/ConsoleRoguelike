using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class TradeFooter : ListFooter<ItemStack, Item>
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


    private ColoredString CreateFooterString(ListData<ItemStack, Item> data)
    {
        float totalWeight = data.Sum(x => x.Item1.Weight);
        string text = $"< Your Gold : [c:r f:AnsiYellowBright]${_hero.Gold}[c:u] - Trader's Gold : [c:r f:AnsiYellowBright]${_trader.Gold}[c:u] >";

        IParser parser = new Default();
        return parser.Parse($"{text}");
    }

    public void Draw(ScreenSurface contents, ListData<ItemStack, Item> data)
    {
        ColoredString footerText = CreateFooterString(data);
        contents.Print(contents.Width / 2 - footerText.Length / 2, contents.Height - 1, footerText);
    }
}