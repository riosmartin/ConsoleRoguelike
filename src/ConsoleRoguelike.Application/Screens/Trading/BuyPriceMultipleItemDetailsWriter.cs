using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trading;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyPriceMultipleItemDetailsWriter : MultiSelectionDetailsWriter<ItemStack, Item>
{
    private readonly PlayerCharacter _hero;
    private Trader _seller;
    private readonly TradingCalculator _tradingCalculator;

    public BuyPriceMultipleItemDetailsWriter(PlayerCharacter hero)
    {
        _hero = hero ?? throw new ArgumentNullException(nameof(hero));
        _tradingCalculator = new TradingCalculator();
    }

    public void SetSeller(Trader seller)
    {
        _seller = seller;
    }


    public void Write(List<ItemStack> parents, List<Item> children, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        List<Item> items = ItemSelectionUtils.GetItemsFromSelection(parents, children);
        int totalBuyPrice = items.Sum(x => _tradingCalculator.CalculateBuyPrice(x, _hero, _seller));
        row++;
        ListDetailsWriterUtils.CreateDefaultLabel($"Buy price : ${totalBuyPrice}", new Point(1, row++), Color.AnsiYellowBright, controls);
        row++;
    }
}