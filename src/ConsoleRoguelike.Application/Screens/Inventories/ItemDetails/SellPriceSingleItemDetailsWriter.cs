using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class SellPriceSingleItemDetailsWriter : SingleItemDetailsWriter
{
    private readonly Character _seller;
    private Character _buyer;
    private readonly TradingCalculator _tradingCalculator;

    public SellPriceSingleItemDetailsWriter(Character seller)
    {
        _seller = seller ?? throw new ArgumentNullException(nameof(seller));
        _tradingCalculator = new TradingCalculator();
    }

    public void SetBuyer(Character buyer)
    {
        _buyer = buyer;
    }

    public void Write(List<ItemStack> itemStacks, ref int row, ControlHost controls)
    {
        
    }

    public void Write(Item item, ref int row, ControlHost controls)
    {
        int sellPrice = _tradingCalculator.CalculateSellPrice(item, _buyer, _seller);
        row++;
        ItemDetailsWriterUtils.CreateDefaultLabel($"Sell price : ${sellPrice}", new Point(1, row++), Color.AnsiYellowBright, controls);
        row++;
    }
}