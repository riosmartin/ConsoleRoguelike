using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class TradeBuyActionsSingleItemWriter : SingleItemDetailsWriter
{
    private readonly Character _buyer;
    private Character _seller;
    private readonly TradingCalculator _tradingCalculator;

    public TradeBuyActionsSingleItemWriter(Character buyer)
    {
        _buyer = buyer;
        _tradingCalculator = new TradingCalculator();
    }

    public void SetSeller(Character seller)
    {
        _seller = seller;
    }

    public void Write(Item item, ref int row, ControlHost controls)
    {
        int currentRow = 0;
        List<Label> actionLabels = new List<Label>();

        int buyPrice = _tradingCalculator.CalculateBuyPrice(item, _buyer, _seller);

        if (_buyer.Gold < buyPrice)
            actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[B] Buy (Not enough gold) ", new Point(1, currentRow++), Color.AnsiRedBright, null));
        else
            actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[B] Buy", new Point(1, currentRow++), ColorExtensions.ItemDetailsActionColor, null));

        Panel panel = ItemDetailsWriterUtils.CreatePanel(actionLabels.Count(), new Point(0, row), controls);

        foreach (Label actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}