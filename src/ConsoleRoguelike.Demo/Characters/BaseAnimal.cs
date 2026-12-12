using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// A creature without a name that decides its actions with an AI and drops raw meat when it dies.
/// </summary>
public abstract class BaseAnimal : Creature
{
    private const int HitChance = 75;
    private const int CritChance = 10;

    private readonly int _meleeDamage;
    private readonly int _meleeSpCost;
    private readonly int _minMeat;
    private readonly int _maxMeat;
    private readonly CharacterAI _ai;

    protected BaseAnimal(Guid id,
                         int maxHp,
                         int maxSp,
                         int meleeDamage,
                         int meleeSpCost,
                         int minMeat,
                         int maxMeat,
                         CharacterAI ai) : base(id, string.Empty, maxHp, maxSp)
    {
        _meleeDamage = meleeDamage;
        _meleeSpCost = meleeSpCost;
        _minMeat = minMeat;
        _maxMeat = maxMeat;
        _ai = ai ?? throw new ArgumentNullException(nameof(ai));
    }

    public override CharacterAction GetAction(World world)
    {
        return _ai.GetAction(this, world);
    }

    public override void OnPlayerLeftMap()
    {
        base.OnPlayerLeftMap();
        _ai.OnPlayerLeftMap();
    }

    public override List<Attack> GetMeleeAttacks(Attackable attackable)
    {
        if (_meleeDamage == 0)
            return new List<Attack>();

        Attack attack = new Attack(this, AttackType.Melee, DamageType.Physical, _meleeDamage, HitChance, CritChance, null);
        return new List<Attack>() { attack };
    }

    public override int GetMeleeAttacksCost()
    {
        return _meleeSpCost;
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
        int meatCount = Rng.Int(_minMeat, _maxMeat);
        for (int i = 0; i < meatCount; i++)
        {
            Item meat = new RawMeat(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(Rng.Int(50, 100)));
            items.Add(meat);
            world.CurrentMap.AddItem(meat, performerPosition, eventBag);
        }

        if (items.Any())
            eventBag.AddEvent(new CharacterDroppedItemsEvent(this, items, performerPosition));
    }
}
