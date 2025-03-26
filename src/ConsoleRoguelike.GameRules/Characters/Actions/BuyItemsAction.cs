using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class BuyItemsAction : CharacterAction
{
    private readonly TradingCalculator _tradingCalculator;
    public Dictionary<CharacterResource, int> ActionCosts { get; }
    public List<Item> Items { get; private set; }
    public Trader Seller { get; private set; }

    public BuyItemsAction(List<Item> items, Trader seller)
    {
        ActionCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 1} };
        Items = items;
        Seller = seller;
        _tradingCalculator = new TradingCalculator();
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Trader buyer = (Trader)performer;
        int totalBuyPrice = Items.Sum(x => _tradingCalculator.CalculateBuyPrice(x, buyer, Seller));
        
        foreach (Item item in Items)
        {
            Seller.RemoveItem(item);
            buyer.AddItem(item);
        }

        Seller.AlterGold(totalBuyPrice, eventBag);
        buyer.AlterGold(-totalBuyPrice, eventBag);

        eventBag.AddEvent(new CharacterBoughtItemsEvent(performer, Items, totalBuyPrice));
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Trader buyer)
            return new InvalidPerformerResult(performer);

        foreach (Item item in Items)
        {
            if (!Seller.HasItem(item))
                return new ItemNotFoundResult(item);
        }

        int totalBuyPrice = Items.Sum(x => _tradingCalculator.CalculateBuyPrice(x, buyer, Seller));

        if (buyer.Gold < totalBuyPrice)
            return new InsufficientGoldResult();

        return new SuccessfulActionResult();
    }
}