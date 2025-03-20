using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class SellActionsSingleItemWriter : SingleItemDetailsWriter
{
    private readonly Hero _hero;
    private Trader _buyer;
    private readonly TradingCalculator _tradingCalculator;

    public SellActionsSingleItemWriter(Hero hero)
    {
        _hero = hero;
        _tradingCalculator = new TradingCalculator();
    }

    public void SetBuyer(Trader buyer)
    {
        _buyer = buyer;
    }

    public void Write(Item item, ref int row, ControlHost controls)
    {
        int currentRow = 0;
        List<Label> actionLabels = new List<Label>();

        int buyPrice = _tradingCalculator.CalculateSellPrice(item, _buyer, _hero);

        if (_buyer.Gold < buyPrice)
            actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[B] Sell (Trader lacks enough gold) ", new Point(1, currentRow++), Color.AnsiRedBright, null));
        else
            actionLabels.Add(ItemDetailsWriterUtils.CreateDefaultLabel("[B] Sell", new Point(1, currentRow++), ColorExtensions.ItemDetailsActionColor, null));

        Panel panel = ItemDetailsWriterUtils.CreatePanel(actionLabels.Count, new Point(0, row), controls);

        foreach (Label actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}