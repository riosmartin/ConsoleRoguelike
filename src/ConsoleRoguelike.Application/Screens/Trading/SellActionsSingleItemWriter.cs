using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trading;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class SellActionsSingleItemWriter : ElementDetailsWriter<Item>
{
    private readonly PlayerCharacter _hero;
    private Trader _buyer;
    private readonly TradingCalculator _tradingCalculator;

    public SellActionsSingleItemWriter(PlayerCharacter hero)
    {
        _hero = hero;
        _tradingCalculator = new TradingCalculator();
    }

    public void SetBuyer(Trader buyer)
    {
        _buyer = buyer;
    }

    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        int currentRow = 0;
        List<ControlBase> actionLabels = new List<ControlBase>();

        int buyPrice = _tradingCalculator.CalculateSellPrice(element, _buyer, _hero);

        if (_buyer.Gold < buyPrice)
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[B] Sell (Trader lacks enough gold) ", new Point(1, currentRow++), Color.AnsiRedBright, null));
        else
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[B] Sell", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));

        Panel panel = ListDetailsWriterUtils.CreatePanel(actionLabels.Count, new Point(0, row), controls);

        foreach (ControlBase actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}