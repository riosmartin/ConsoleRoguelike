using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class SellPriceSingleItemDetailsWriter : ElementDetailsWriter<Item>
{
    private readonly PlayerCharacter _hero;
    private Trader _buyer;

    public SellPriceSingleItemDetailsWriter(PlayerCharacter hero)
    {
        _hero = hero ?? throw new ArgumentNullException(nameof(hero));
    }

    public void SetBuyer(Trader buyer)
    {
        _buyer = buyer;
    }

    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        int sellPrice = SellItemsAction.CalculateSellPrice(element, _buyer, _hero);
        row++;
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-sell-price", ("price", sellPrice)), new Point(1, row++), Color.AnsiYellowBright, controls);
        row++;
    }
}