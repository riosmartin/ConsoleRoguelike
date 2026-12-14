using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyActionsItemStackWriter : ElementDetailsWriter<ItemStack>
{
    private readonly PlayerCharacter _hero;
    private Trader _seller;

    public BuyActionsItemStackWriter(PlayerCharacter hero)
    {
        _hero = hero;
    }

    public void SetSeller(Trader seller)
    {
        _seller = seller;
    }

    public void Write(ItemStack element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        int currentRow = 0;
        List<ControlBase> actionLabels = new List<ControlBase>();

        int totalBuyPrice = element.Children.Sum(x => BuyItemsAction.CalculateBuyPrice(x, _hero, _seller));

        if (_hero.Gold < totalBuyPrice)
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-buy-all-not-enough-gold"), new Point(1, currentRow++), Color.AnsiRedBright, null));
        else
            actionLabels.Add(ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-buy-all"), new Point(1, currentRow++), ColorExtensions.DetailsActionColor, null));

        Panel panel = ListDetailsWriterUtils.CreatePanel(actionLabels.Count, new Point(0, row), controls);

        foreach (ControlBase actionLabel in actionLabels)
        {
            panel.Add(actionLabel);
        }

        row++;
    }
}