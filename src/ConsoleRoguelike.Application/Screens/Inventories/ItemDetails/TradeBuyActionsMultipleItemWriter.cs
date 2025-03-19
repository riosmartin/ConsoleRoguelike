using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class TradeBuyActionsMultipleItemWriter : MultipleItemDetailsWriter
{
    private readonly Character _buyer;
    private Character _seller;
    private readonly TradingCalculator _tradingCalculator;

    public TradeBuyActionsMultipleItemWriter(Character buyer)
    {
        _buyer = buyer;
        _tradingCalculator = new TradingCalculator();
    }

    public void SetSeller(Character seller)
    {
        _seller = seller;
    }

    public void Write(List<ItemStack> itemStacks, ref int row, ControlHost controls)
    {
        int currentRow = 0;
        List<Label> actionLabels = new List<Label>();

        int totalBuyPrice = itemStacks.Sum(itemStack => itemStack.Items.Sum(x => _tradingCalculator.CalculateBuyPrice(x, _buyer, _seller)));

        if (_buyer.Gold < totalBuyPrice)
            actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[B] Buy all (Not enough gold) ", new Point(1, currentRow++), Color.AnsiRedBright, null));
        else
            actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[B] Buy all", new Point(1, currentRow++), ColorExtensions.ItemDetailsActionColor, null));

        Panel panel = ItemDetailsWriterUtils.CreatePanel(actionLabels.Count(), new Point(0, row), controls);

        foreach (Label actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}