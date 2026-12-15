using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class SellListScreen : TradeListScreen
{
    private readonly SellPriceColumn _sellPriceColumn;

    public SellListScreen(int width,
                          int height,
                          PlayerCharacter hero,
                          ListFooter<ItemStack> footer) : base(GameTexts.Instance.Get("ui-sell-title"), width, height, CreateColumns(hero), footer)
    {
        _sellPriceColumn = (SellPriceColumn)_columns.Single(x => x is SellPriceColumn);
    }

    public void SetBuyer(Trader buyer)
    {
        _sellPriceColumn.SetBuyer(buyer);
    }

    private static List<ListColumn<ItemStack, Item>> CreateColumns(PlayerCharacter hero)
    {
        return new List<ListColumn<ItemStack, Item>>()
        {
            new InventoryItemNameColumn(42, hero),
            new WeightColumn(10),
            new ConditionColumn(10),
            new QualityColumn(10),
            new ValueColumn(10),
            new SellPriceColumn(10, hero)
        };
    }

}