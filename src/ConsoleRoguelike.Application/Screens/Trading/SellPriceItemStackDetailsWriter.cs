using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Trading;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class SellPriceItemStackDetailsWriter : ElementDetailsWriter<ItemStack>
{
    private readonly PlayerCharacter _hero;
    private Trader _buyer;
    private readonly TradingCalculator _tradingCalculator;

    public SellPriceItemStackDetailsWriter(PlayerCharacter hero)
    {
        _hero = hero ?? throw new ArgumentNullException(nameof(hero));
        _tradingCalculator = new TradingCalculator();
    }

    public void SetBuyer(Trader buyer)
    {
        _buyer = buyer;
    }

    public void Write(ItemStack element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        int totalSellPrice = element.Children.Sum(x => _tradingCalculator.CalculateSellPrice(x, _buyer, _hero));
        row++;
        ListDetailsWriterUtils.CreateDefaultLabel($"Sell price : ${totalSellPrice}", new Point(1, row++), Color.AnsiYellowBright, controls);
        row++;
    }
}