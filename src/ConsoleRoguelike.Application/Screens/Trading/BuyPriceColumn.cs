using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyPriceColumn : ListColumn<ItemStack, Item>
{
    private readonly Trader _buyer;
    private Trader _seller;
    public int Width { get; }

    public BuyPriceColumn(int width, Trader buyer)
    {
        Width = width;
        _buyer = buyer;
    }

    public void SetSeller(Trader seller)
    {
        _seller = seller;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center(GameTexts.Instance.Get("ui-column-buy-price"), Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        int totalBuyPrice = parent.Children.Sum(x => BuyItemsAction.CalculateBuyPrice(x, _buyer, _seller));
        return StringParsing.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${totalBuyPrice}", Width)}");
    }

    public ColoredString GetChildContent(Item child)
    {
        return StringParsing.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${BuyItemsAction.CalculateBuyPrice(child, _buyer, _seller)}", Width)}");
    }
}