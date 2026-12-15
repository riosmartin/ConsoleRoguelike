using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class SellItemsAction : CharacterAction
{
    private const float SellMultiplier = 0.5f;
    public List<Item> Items { get; }
    public Trader Buyer { get; }

    public SellItemsAction(List<Item> items, Trader buyer)
    {
        Items = items ?? throw new ArgumentNullException(nameof(items));
        Buyer = buyer ?? throw new ArgumentNullException(nameof(buyer));
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Trader seller = (Trader)performer;
        int totalSellPrice = Items.Sum(x => CalculateSellPrice(x, Buyer, seller));
        
        foreach (Item item in Items)
        {
            if (seller is Equipper equipper && item is Equipment equipment)
            {
                foreach (BodyPart bodyPart in equipment.BodyParts)
                {
                    if (equipper.GetEquipment(bodyPart)?.Id == item.Id)
                        equipper.UnequipItem(bodyPart, eventBag);
                }
            }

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

        int totalSellPrice = Items.Sum(x => CalculateSellPrice(x, Buyer, seller));

        if (Buyer.Gold < totalSellPrice)
            return new InsufficientGoldResult();

        return new SuccessfulActionResult();
    }

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
    }

    public static int CalculateSellPrice(Item item, Trader buyer, Trader seller)
    {
        return (int)(item.Value * (SellMultiplier + buyer.Bartering / 400f));
    }
}