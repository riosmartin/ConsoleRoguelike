using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseItem : Item
{
    public Guid Id { get; private set; }
    public ItemCategory Category { get; private set; }
    public ItemType Type { get; private set; }
    public ResourceI Condition { get; private set; }
    public float Weight { get; private set; }
    public int Quality { get; private set; }
    public int BaseValue { get; private set; }
    public Equipment Equipment { get; private set; }
    public SelfTargetItemUse UseOnSelf { get; private set; }
    public TileTargetItemUse UseOnTile { get; private set; }
    public MeleeAttack MeleeAttack { get; private set; }
    public RangedAttack RangedAttack { get; private set; }
    public WorldRoundItemReactor WorldRoundReactor { get; private set; }
    

    public BaseItem(Guid id, 
                    ItemCategory itemCategory, 
                    ResourceI condition, 
                    float weight, 
                    int quality, 
                    int baseValue)
    {
        Id = id;
        Category = itemCategory;
        Condition = condition ?? throw new ArgumentNullException(nameof(condition));
        Weight = weight;
        Quality = quality;
        BaseValue = baseValue;
    }

    public int Value => (int)(BaseValue * (0.5f + Condition.Ratio() / 2));

    public void AlterCondition(int deltaCondition, EventBag eventBag)
    {
        Condition.AlterCurrentValue(deltaCondition);
    }

    public void SetCategory(ItemCategory category)
    {
        Category = category;
    }

    public void SetType(ItemType type)
    {
        Type = type;
    }

    public void SetMeleeAttack(MeleeAttack meleeAttack)
    {
        MeleeAttack = meleeAttack;
    }

    public void SetRangedAttack(RangedAttack rangedAttack)
    {
        RangedAttack = rangedAttack;
    }

    public void SetEquipment(Equipment equipment)
    {
        Equipment = equipment;
    }

    public void SetUseOnSelf(SelfTargetItemUse useOnSelf)
    {
        UseOnSelf = useOnSelf;
    }

    public void SetUseOnTile(TileTargetItemUse useOnTile)
    {
        UseOnTile = useOnTile;
    }

    public void SetWorldRoundReactor(WorldRoundItemReactor worldRoundReactor)
    {
        WorldRoundReactor = worldRoundReactor;
    }
}