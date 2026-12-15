using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// A tough citizen with a shop: it never leaves its place, hits back whoever attacks it, and doesn't serve the enemies of the city.
/// What it wears is its own: it isn't for sale, and it can't be stolen.
/// </summary>
public abstract class BaseTrader : BaseNpc
{
    private const int TraderMaxHp = 300;
    private const int TraderMaxSp = 50;
    //Enough for all its stock and what it buys. The capacity isn't enforced yet.
    private const int TraderCarryingCapacity = 10000;

    protected BaseTrader(Guid id, string name, Conversation conversation) : base(id, name, TraderMaxHp, TraderMaxSp, conversation, CreateAI())
    {
        AddFaction(CharacterFaction.Citizen);
        AlterStat(CharacterStat.CarryingCapacity, TraderCarryingCapacity, new EventBag());
    }

    public abstract override bool Buys(Item item);

    public override List<Item> GetItemsForSale()
    {
        return GetItemsNotWorn();
    }

    public override List<Item> GetStealableItems()
    {
        return GetItemsNotWorn();
    }

    public override bool RefusesService(Character customer, World world)
    {
        return Lindernix.IsWanted(customer, world);
    }

    private List<Item> GetItemsNotWorn()
    {
        return GetItems().Where(x => x is not Equipment equipment || LocateEquipment(equipment) is null).ToList();
    }

    private static CharacterAI CreateAI()
    {
        return new CharacterAI(new AttackBehavior(new CharacterDetector(), false));
    }
}
