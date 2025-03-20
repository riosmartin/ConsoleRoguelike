using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyPriceSingleItemDetailsWriter : SingleItemDetailsWriter
{
    private readonly Trader _buyer;
    private Trader _seller;
    private readonly TradingCalculator _tradingCalculator;

    public BuyPriceSingleItemDetailsWriter(Trader buyer)
    {
        _buyer = buyer ?? throw new ArgumentNullException(nameof(buyer));
        _tradingCalculator = new TradingCalculator();
    }

    public void SetSeller(Trader seller)
    {
        _seller = seller;
    }

    public void Write(Item item, ref int row, ControlHost controls)
    {

        int buyPrice = _tradingCalculator.CalculateBuyPrice(item, _buyer, _seller);
        row++;
        ItemDetailsWriterUtils.CreateDefaultLabel($"Buy price : ${buyPrice}", new Point(1, row++), Color.AnsiYellowBright, controls);
        row++;
    }
}