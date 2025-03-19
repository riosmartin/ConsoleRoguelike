using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class BuyItemsAction : CharacterAction
{
    private readonly TradingCalculator _tradingCalculator;
    public Dictionary<CharacterResource, int> ActionCosts { get; }
    public List<Item> Items { get; private set; }
    public TradeStand TradeStand { get; private set; }

    public BuyItemsAction(List<Item> items, TradeStand tradeStand)
    {
        ActionCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 1} };
        Items = items;
        TradeStand = tradeStand;
        _tradingCalculator = new TradingCalculator();
    }

    public void Perform(Character performer, GameState gameState, EventBag eventBag)
    {
        int totalBuyPrice = Items.Sum(x => _tradingCalculator.CalculateBuyPrice(x, performer, TradeStand.Owner));
        
        foreach (Item item in Items)
        {
            TradeStand.RemoveItem(item);
            performer.AddItem(item);
        }

        TradeStand.Owner.AlterGold(totalBuyPrice, eventBag);
        performer.AlterGold(-totalBuyPrice, eventBag);

        eventBag.AddEvent(new CharacterBoughtItemsEvent(performer, Items, totalBuyPrice));
    }

    public ActionResult Validate(Character performer, GameState gameState)
    {
        foreach (Item item in Items)
        {
            if (!TradeStand.Contains(item))
                return new ItemNotFoundResult(item);
        }

        int totalBuyPrice = Items.Sum(x => _tradingCalculator.CalculateBuyPrice(x, performer, TradeStand.Owner));

        if (performer.Gold < totalBuyPrice)
            return new InsufficientGoldResult();

        return new SuccessfulActionResult();
    }
}