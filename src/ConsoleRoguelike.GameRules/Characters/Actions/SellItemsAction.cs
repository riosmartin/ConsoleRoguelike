using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Skills;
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
        int xp = SkillExperience.ValueXp(Items);
        
        foreach (Item item in Items)
        {
            if (seller is Equipper equipper)
                equipper.UnequipIfEquipped(item, eventBag);

            seller.RemoveItem(item);
            Buyer.AddItem(item);
        }

        Buyer.AlterGold(-totalSellPrice, eventBag);
        seller.AlterGold(+totalSellPrice, eventBag);

        eventBag.AddEvent(new CharacterSoldItemsEvent(performer, Items, totalSellPrice));
        SkillExperience.Award(performer, CharacterSkill.Persuasion, xp, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Trader seller)
            return new InvalidPerformerResult(performer);

        if (Buyer is Maps.TileInhabitant inhabitant && world.IsServiceClosed(inhabitant))
            return new ShopClosedResult();
        if (!Buyer.Serves(performer, world))
            return new InvalidTargetResult();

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

    public bool ConsumesTurn => false;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
    }

    public static int CalculateSellPrice(Item item, Trader buyer, Trader seller)
    {
        return (int)(item.Value * (SellMultiplier + seller.GetPriceBartering() / 400f));
    }
}
