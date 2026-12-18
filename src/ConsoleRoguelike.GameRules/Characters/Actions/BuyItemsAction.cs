using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class BuyItemsAction : CharacterAction
{
    private const float BuyMultiplier = 2f;
    public List<Item> Items { get; }
    public Trader Seller { get; }

    public BuyItemsAction(List<Item> items, Trader seller)
    {
        Items = items;
        Seller = seller;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Trader buyer = (Trader)performer;
        int totalBuyPrice = Items.Sum(x => CalculateBuyPrice(x, buyer, Seller));
        int xp = SkillExperience.ValueXp(Items);
        
        foreach (Item item in Items)
        {
            if (Seller is Equipper equipper)
                equipper.UnequipIfEquipped(item, eventBag);

            Seller.RemoveItem(item);
            buyer.AddItem(item);
        }

        Seller.AlterGold(totalBuyPrice, eventBag);
        buyer.AlterGold(-totalBuyPrice, eventBag);

        eventBag.AddEvent(new CharacterBoughtItemsEvent(performer, Items, totalBuyPrice));
        SkillExperience.Award(performer, CharacterSkill.Persuasion, xp, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Trader buyer)
            return new InvalidPerformerResult(performer);

        if (Seller is Maps.TileInhabitant inhabitant && world.IsServiceClosed(inhabitant))
            return new ShopClosedResult();
        if (!Seller.Serves(performer, world))
            return new InvalidTargetResult();

        foreach (Item item in Items)
        {
            if (!Seller.HasItem(item))
                return new ItemNotFoundResult(item);
        }

        int totalBuyPrice = Items.Sum(x => CalculateBuyPrice(x, buyer, Seller));

        if (buyer.Gold < totalBuyPrice)
            return new InsufficientGoldResult();

        return new SuccessfulActionResult();
    }

    public bool ConsumesTurn => false;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
    }

    public static int CalculateBuyPrice(Item item, Trader buyer, Trader seller)
    {
        return (int)(item.Value * (BuyMultiplier - buyer.GetPriceBartering() / 200f));
    }
}
