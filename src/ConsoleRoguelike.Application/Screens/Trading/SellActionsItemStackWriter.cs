using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Trading;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class SellActionsItemStackWriter : ElementDetailsWriter<ItemStack>
{
    private readonly PlayerCharacter _hero;
    private Trader _buyer;
    private readonly TradingCalculator _tradingCalculator;

    public SellActionsItemStackWriter(PlayerCharacter hero)
    {
        _hero = hero;
        _tradingCalculator = new TradingCalculator();
    }

    public void SetBuyer(Trader buyer)
    {
        _buyer = buyer;
    }

    public void Write(ItemStack element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        int currentRow = 0;
        List<ControlBase> actionLabels = new List<ControlBase>();
        int totalBuyPrice = element.Children.Sum(x => _tradingCalculator.CalculateSellPrice(x, _buyer, _hero));

        if (_buyer.Gold < totalBuyPrice)
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[B] Sell all (Trader lacks enough gold) ", new Point(1, currentRow++), Color.AnsiRedBright, null));
        else
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[B] Sell all", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));

        Panel panel = ListDetailsWriterUtils.CreatePanel(actionLabels.Count, new Point(0, row), controls);

        foreach (ControlBase actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}