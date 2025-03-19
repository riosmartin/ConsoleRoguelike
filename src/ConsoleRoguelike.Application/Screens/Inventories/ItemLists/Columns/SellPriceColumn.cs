using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class SellPriceColumn : ItemListColumn
{
    private readonly IParser _parser;
    private readonly TradingCalculator _tradingCalculator;
    private readonly Character _seller;
    private Character _buyer;
    public int Width { get; }

    public SellPriceColumn(int width, Character seller)
    {
        Width = width;
        _parser = new Default();
        _tradingCalculator = new TradingCalculator();
        _seller = seller;
    }

    public void SetBuyer(Character buyer)
    {
        _buyer = buyer;
    }

    public ColoredString GetHeader()
    {
        return _parser.Parse(StringAlignment.Center("Sell Price", Width));
    }

    public ColoredString GetItemContent(Item item, bool shortVersion)
    {
        return _parser.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${_tradingCalculator.CalculateSellPrice(item, _buyer, _seller)}", Width)}");
    }

    public ColoredString GetStackContent(ItemStack itemStack)
    {
        int totalSellPrice = itemStack.Items.Sum(x => _tradingCalculator.CalculateSellPrice(x, _buyer, _seller));
        return _parser.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${totalSellPrice}", Width)}");
    }
}