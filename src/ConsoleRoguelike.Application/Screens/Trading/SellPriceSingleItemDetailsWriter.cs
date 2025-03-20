using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class SellPriceSingleItemDetailsWriter : SingleItemDetailsWriter
{
    private readonly Hero _hero;
    private Trader _buyer;
    private readonly TradingCalculator _tradingCalculator;

    public SellPriceSingleItemDetailsWriter(Hero hero)
    {
        _hero = hero ?? throw new ArgumentNullException(nameof(hero));
        _tradingCalculator = new TradingCalculator();
    }

    public void SetBuyer(Trader buyer)
    {
        _buyer = buyer;
    }

    public void Write(Item item, ref int row, ControlHost controls)
    {
        int sellPrice = _tradingCalculator.CalculateSellPrice(item, _buyer, _hero);
        row++;
        ItemDetailsWriterUtils.CreateDefaultLabel($"Sell price : ${sellPrice}", new Point(1, row++), Color.AnsiYellowBright, controls);
        row++;
    }
}