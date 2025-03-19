using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class SellItemsAction : CharacterAction
{
    private readonly TradingCalculator _tradingCalculator;
    public Dictionary<CharacterResource, int> ActionCosts { get; }
    public List<Item> Items { get; private set; }
    public TradeStand TradeStand { get; private set; }

    public SellItemsAction(List<Item> items, TradeStand tradeStand)
    {
        ActionCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 1} };
        Items = items;
        TradeStand = tradeStand;
        _tradingCalculator = new TradingCalculator();
    }

    public void Perform(Character performer, GameState gameState, EventBag eventBag)
    {
        int totalSellPrice = Items.Sum(x => _tradingCalculator.CalculateSellPrice(x, TradeStand.Owner, performer));
        
        foreach (Item item in Items)
        {
            performer.RemoveItem(item);
            TradeStand.AddItem(item);
        }

        TradeStand.Owner.AlterGold(-totalSellPrice, eventBag);
        performer.AlterGold(+totalSellPrice, eventBag);

        eventBag.AddEvent(new CharacterSoldItemsEvent(performer, Items, totalSellPrice));
    }

    public ActionResult Validate(Character performer, GameState gameState)
    {
        foreach (Item item in Items)
        {
            if (!performer.HasItem(item))
                return new ItemNotFoundResult(item);
        }

        int totalSellPrice = Items.Sum(x => _tradingCalculator.CalculateSellPrice(x, TradeStand.Owner, performer));

        if (TradeStand.Owner.Gold < totalSellPrice)
            return new InsufficientGoldResult();

        return new SuccessfulActionResult();
    }
}