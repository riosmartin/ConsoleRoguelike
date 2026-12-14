using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyPriceMultipleItemDetailsWriter : MultiSelectionDetailsWriter<ItemStack, Item>
{
    private readonly PlayerCharacter _hero;
    private Trader _seller;

    public BuyPriceMultipleItemDetailsWriter(PlayerCharacter hero)
    {
        _hero = hero ?? throw new ArgumentNullException(nameof(hero));
    }

    public void SetSeller(Trader seller)
    {
        _seller = seller;
    }


    public void Write(List<ItemStack> parents, List<Item> children, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        List<Item> items = ItemSelectionUtils.GetItemsFromSelection(parents, children);
        int totalBuyPrice = items.Sum(x => BuyItemsAction.CalculateBuyPrice(x, _hero, _seller));
        row++;
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-buy-price", ("price", totalBuyPrice)), new Point(1, row++), Color.AnsiYellowBright, controls);
        row++;
    }
}