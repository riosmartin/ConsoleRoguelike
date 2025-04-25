using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trading;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyPriceSingleItemDetailsWriter : ElementDetailsWriter<Item>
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

    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {

        int buyPrice = _tradingCalculator.CalculateBuyPrice(element, _buyer, _seller);
        row++;
        ListDetailsWriterUtils.CreateDefaultLabel($"Buy price : ${buyPrice}", new Point(1, row++), Color.AnsiYellowBright, controls);
        row++;
    }
}