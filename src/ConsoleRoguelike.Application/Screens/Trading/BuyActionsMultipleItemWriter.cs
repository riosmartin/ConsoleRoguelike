using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trading;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyActionsMultipleItemWriter : MultiSelectionDetailsWriter<ItemStack, Item>
{
    private readonly PlayerCharacter _hero;
    private Trader _seller;
    private readonly TradingCalculator _tradingCalculator;

    public BuyActionsMultipleItemWriter(PlayerCharacter hero)
    {
        _hero = hero;
        _tradingCalculator = new TradingCalculator();
    }

    public void SetSeller(Trader seller)
    {
        _seller = seller;
    }

    public void Write(List<ItemStack> parents, List<Item> children, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        int currentRow = 0;
        List<ControlBase> actionLabels = new List<ControlBase>();

        List<Item> items = ItemSelectionUtils.GetItemsFromSelection(parents, children);

        int totalBuyPrice = items.Sum(x => _tradingCalculator.CalculateBuyPrice(x, _hero, _seller));

        if (_hero.Gold < totalBuyPrice)
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[B] Buy all (Not enough gold) ", new Point(1, currentRow++), Color.AnsiRedBright, null));
        else
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel("[B] Buy all", new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));

        Panel panel = ListDetailsWriterUtils.CreatePanel(actionLabels.Count, new Point(0, row), controls);

        foreach (ControlBase actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}