using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyPriceMultipleItemDetailsWriter : MultipleItemDetailsWriter
{
    private readonly Hero _hero;
    private Trader _seller;
    private readonly TradingCalculator _tradingCalculator;

    public BuyPriceMultipleItemDetailsWriter(Hero hero)
    {
        _hero = hero ?? throw new ArgumentNullException(nameof(hero));
        _tradingCalculator = new TradingCalculator();
    }

    public void SetSeller(Trader seller)
    {
        _seller = seller;
    }

    public void Write(List<ItemStack> itemStacks, ref int row, ControlHost controls)
    {
        int totalBuyPrice = itemStacks.Sum(itemStack => itemStack.Items.Sum(x => _tradingCalculator.CalculateBuyPrice(x, _hero, _seller)));
        row++;
        ItemDetailsWriterUtils.CreateDefaultLabel($"Buy price : ${totalBuyPrice}", new Point(1, row++), Color.AnsiYellowBright, controls);
        row++;
    }
}