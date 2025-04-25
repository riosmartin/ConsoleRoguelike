using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trading;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class SellItemsAction : CharacterAction
{
    private const int BaseSpCost = 25;
    private readonly TradingCalculator _tradingCalculator;
    public List<Item> Items { get; private set; }
    public Trader Buyer { get; private set; }

    public SellItemsAction(List<Item> items, Trader buyer)
    {
        Items = items;
        Buyer = buyer;
        _tradingCalculator = new TradingCalculator();
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Trader seller = (Trader)performer;
        int totalSellPrice = Items.Sum(x => _tradingCalculator.CalculateSellPrice(x, Buyer, seller));
        
        foreach (Item item in Items)
        {
            seller.RemoveItem(item);
            Buyer.AddItem(item);
        }

        Buyer.AlterGold(-totalSellPrice, eventBag);
        seller.AlterGold(+totalSellPrice, eventBag);

        eventBag.AddEvent(new CharacterSoldItemsEvent(performer, Items, totalSellPrice));
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Trader seller)
            return new InvalidPerformerResult(performer);

        foreach (Item item in Items)
        {
            if (!seller.HasItem(item))
                return new ItemNotFoundResult(item);
        }

        int totalSellPrice = Items.Sum(x => _tradingCalculator.CalculateSellPrice(x, Buyer, seller));

        if (Buyer.Gold < totalSellPrice)
            return new InsufficientGoldResult();

        return new SuccessfulActionResult();
    }

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int> { { CharacterResource.Sp, BaseSpCost } };
    }
}