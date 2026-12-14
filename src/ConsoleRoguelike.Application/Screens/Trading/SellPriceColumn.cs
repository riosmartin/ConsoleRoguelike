using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class SellPriceColumn : ListColumn<ItemStack, Item>
{
    private readonly PlayerCharacter _hero;
    private Trader _buyer;
    public int Width { get; }

    public SellPriceColumn(int width, PlayerCharacter hero)
    {
        Width = width;
        _hero = hero;
    }

    public void SetBuyer(Trader buyer)
    {
        _buyer = buyer;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center(GameTexts.Instance.Get("ui-column-sell-price"), Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        int totalSellPrice = parent.Children.Sum(x => SellItemsAction.CalculateSellPrice(x, _buyer, _hero));
        return StringParsing.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${totalSellPrice}", Width)}");
    }

    public ColoredString GetChildContent(Item child)
    {
        return StringParsing.Parse($"[c:r f:AnsiYellowBright]{StringAlignment.Center($"${SellItemsAction.CalculateSellPrice(child, _buyer, _hero)}", Width)}");
    }
}