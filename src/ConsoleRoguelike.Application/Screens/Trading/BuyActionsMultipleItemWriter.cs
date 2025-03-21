using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyActionsMultipleItemWriter : MultiSelectionDetailsWriter<ItemStack, Item>
{
    private readonly Hero _hero;
    private Trader _seller;
    private readonly TradingCalculator _tradingCalculator;

    public BuyActionsMultipleItemWriter(Hero hero)
    {
        _hero = hero;
        _tradingCalculator = new TradingCalculator();
    }

    public void SetSeller(Trader seller)
    {
        _seller = seller;
    }

    public void Write(List<ItemStack> parents, List<Item> children, ref int row, ControlHost controls)
    {
        int currentRow = 0;
        List<Label> actionLabels = new List<Label>();

        List<Item> items = ItemSelectionUtils.GetItemsFromSelection(parents, children);

        int totalBuyPrice = items.Sum(x => _tradingCalculator.CalculateBuyPrice(x, _hero, _seller));

        if (_hero.Gold < totalBuyPrice)
            actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[B] Buy all (Not enough gold) ", new Point(1, currentRow++), Color.AnsiRedBright, null));
        else
            actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[B] Buy all", new Point(1, currentRow++), ColorExtensions.ItemDetailsActionColor, null));

        Panel panel = ItemDetailsWriterUtils.CreatePanel(actionLabels.Count, new Point(0, row), controls);

        foreach (Label actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}