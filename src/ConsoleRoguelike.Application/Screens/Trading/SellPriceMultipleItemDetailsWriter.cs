using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trading;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class SellPriceMultipleItemDetailsWriter : MultiSelectionDetailsWriter<ItemStack, Item>
{
    private readonly PlayerCharacter _hero;
    private Trader _buyer;
    private readonly TradingCalculator _tradingCalculator;

    public SellPriceMultipleItemDetailsWriter(PlayerCharacter hero)
    {
        _hero = hero ?? throw new ArgumentNullException(nameof(hero));
        _tradingCalculator = new TradingCalculator();
    }

    public void SetBuyer(Trader buyer)
    {
        _buyer = buyer;
    }


    public void Write(List<ItemStack> parents, List<Item> children, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        List<Item> items = ItemSelectionUtils.GetItemsFromSelection(parents, children);
        int totalSellPrice = items.Sum(x => _tradingCalculator.CalculateSellPrice(x, _buyer, _hero));
        row++;
        ListDetailsWriterUtils.CreateDefaultLabel($"Sell price : ${totalSellPrice}", new Point(1, row++), Color.AnsiYellowBright, controls);
        row++;
    }
}