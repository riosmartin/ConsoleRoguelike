using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyPriceSingleItemDetailsWriter : ElementDetailsWriter<Item>
{
    private readonly Trader _buyer;
    private Trader _seller;

    public BuyPriceSingleItemDetailsWriter(Trader buyer)
    {
        _buyer = buyer ?? throw new ArgumentNullException(nameof(buyer));
    }

    public void SetSeller(Trader seller)
    {
        _seller = seller;
    }

    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {

        int buyPrice = BuyItemsAction.CalculateBuyPrice(element, _buyer, _seller);
        row++;
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-buy-price", ("price", buyPrice)), new Point(1, row++), Color.AnsiYellowBright, controls);
        row++;
    }
}