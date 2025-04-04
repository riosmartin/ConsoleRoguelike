using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class SellPriceColumn : ListColumn<ItemStack, Item>
{
    private readonly TradingCalculator _tradingCalculator;
    private readonly Hero _hero;
    private Trader _buyer;
    public int Width { get; }

    public SellPriceColumn(int width, Hero hero)
    {
        Width = width;
        _tradingCalculator = new TradingCalculator();
        _hero = hero;
    }

    public void SetBuyer(Trader buyer)
    {
        _buyer = buyer;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center("Sell Price", Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        int totalSellPrice = parent.Children.Sum(x => _tradingCalculator.CalculateSellPrice(x, _buyer, _hero));
        return StringParsing.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${totalSellPrice}", Width)}");
    }

    public ColoredString GetChildContent(Item child)
    {
        return StringParsing.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${_tradingCalculator.CalculateSellPrice(child, _buyer, _hero)}", Width)}");
    }
}