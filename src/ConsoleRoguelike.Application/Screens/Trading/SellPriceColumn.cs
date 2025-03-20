using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class SellPriceColumn : ItemListColumn
{
    private readonly IParser _parser;
    private readonly TradingCalculator _tradingCalculator;
    private readonly Hero _hero;
    private Trader _buyer;
    public int Width { get; }

    public SellPriceColumn(int width, Hero hero)
    {
        Width = width;
        _parser = new Default();
        _tradingCalculator = new TradingCalculator();
        _hero = hero;
    }

    public void SetBuyer(Trader buyer)
    {
        _buyer = buyer;
    }

    public ColoredString GetHeader()
    {
        return _parser.Parse(StringAlignment.Center("Sell Price", Width));
    }

    public ColoredString GetItemContent(Item item, bool shortVersion)
    {
        return _parser.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${_tradingCalculator.CalculateSellPrice(item, _buyer, _hero)}", Width)}");
    }

    public ColoredString GetStackContent(ItemStack itemStack)
    {
        int totalSellPrice = itemStack.Items.Sum(x => _tradingCalculator.CalculateSellPrice(x, _buyer, _hero));
        return _parser.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${totalSellPrice}", Width)}");
    }
}