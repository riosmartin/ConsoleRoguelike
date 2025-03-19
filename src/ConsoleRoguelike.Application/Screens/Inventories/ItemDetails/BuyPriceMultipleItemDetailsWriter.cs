using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class BuyPriceMultipleItemDetailsWriter : MultipleItemDetailsWriter
{
    private readonly Character _buyer;
    private Character _seller;
    private readonly TradingCalculator _tradingCalculator;

    public BuyPriceMultipleItemDetailsWriter(Character buyer)
    {
        _buyer = buyer ?? throw new ArgumentNullException(nameof(buyer));
        _tradingCalculator = new TradingCalculator();
    }

    public void SetSeller(Character seller)
    {
        _seller = seller;
    }

    public void Write(List<ItemStack> itemStacks, ref int row, ControlHost controls)
    {
        int totalBuyPrice = itemStacks.Sum(itemStack => itemStack.Items.Sum(x => _tradingCalculator.CalculateBuyPrice(x, _buyer, _seller)));
        row++;
        ItemDetailsWriterUtils.CreateDefaultLabel($"Buy price : ${totalBuyPrice}", new Point(1, row++), Color.AnsiYellowBright, controls);
        row++;
    }
}