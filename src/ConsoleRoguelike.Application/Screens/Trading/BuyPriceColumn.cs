using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyPriceColumn : ListColumn<ItemStack, Item>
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

    public ColoredString GetParentContent(ItemStack parent)
    {
        int totalBuyPrice = parent.Items.Sum(x => _tradingCalculator.CalculateBuyPrice(x, _buyer, _seller));
        return _parser.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${totalBuyPrice}", Width)}");
    }

    public ColoredString GetChildContent(Item child, bool shortVersion)
    {
        return _parser.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${_tradingCalculator.CalculateBuyPrice(child, _buyer, _seller)}", Width)}");
    }
}