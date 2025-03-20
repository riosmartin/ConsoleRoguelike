using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyPriceColumn : ItemListColumn
{
    private readonly IParser _parser;
    private readonly TradingCalculator _tradingCalculator;
    private readonly Trader _buyer;
    private Trader _seller;
    public int Width { get; }

    public BuyPriceColumn(int width, Trader buyer)
    {
        Width = width;
        _parser = new Default();
        _tradingCalculator = new TradingCalculator();
        _buyer = buyer;
    }

    public void SetSeller(Trader seller)
    {
        _seller = seller;
    }

    public ColoredString GetHeader()
    {
        return _parser.Parse(StringAlignment.Center("Buy Price", Width));
    }

    public ColoredString GetItemContent(Item item, bool shortVersion)
    {
        return _parser.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${_tradingCalculator.CalculateBuyPrice(item, _buyer, _seller)}", Width)}");
    }

    public ColoredString GetStackContent(ItemStack itemStack)
    {
        int totalBuyPrice = itemStack.Items.Sum(x => _tradingCalculator.CalculateBuyPrice(x, _buyer, _seller));
        return _parser.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${totalBuyPrice}", Width)}");
    }
}