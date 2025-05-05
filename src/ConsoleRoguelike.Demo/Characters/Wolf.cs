using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters;

public class Wolf : BaseCharacter
{
    public Wolf(Guid id, string name, int maxHp, int maxSp) : base(id, name, maxHp, maxSp)
    {

    }

    public override CharacterAction GetAction(World world)
    {
        throw new NotImplementedException();
    }

    public override List<Attack> GetMeleeAttacks(Attackable attackable)
    {
        Attack attack = new Attack(this, AttackType.Melee, DamageType.Physical, 15, 75, 10, null);
        return new List<Attack>() { attack };
    }

    public override int GetMeleeAttacksCost()
    {
        return 75;
    }

    public override List<Attack> GetRangedAttacks(Attackable attackable)
    {
        return new List<Attack>();
    }

    public override int GetRangedAttacksCost()
    {
        return 0;
    }

    protected override void OnBeforeDying(World world, EventBag eventBag)
    {
        Point performerPosition = world.CurrentMap.GetInhabitantPosition(this);
        List<Item> items = new List<Item>();
        Random rnd = new Random();
        int meatCount = rnd.Next(3, 6);
        for (int i = 0; i < meatCount; i++)
        {
            Item meat = new RawMeat(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(rnd.Next(50, 101)));
            items.Add(meat);
            world.CurrentMap.AddItem(meat, performerPosition, eventBag);
        }
        eventBag.AddEvent(new CharacterDroppedItemsEvent(this, items, performerPosition));
    }
}