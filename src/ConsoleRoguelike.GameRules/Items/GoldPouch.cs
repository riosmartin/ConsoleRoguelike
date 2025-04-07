using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Items;

public class GoldPouch : Item
{
    public Guid Id { get; private set; }
    public int BaseValue { get; private set; }
    public ItemCondition Condition => new ItemCondition(0);
    public ItemQuality Quality => new ItemQuality(0);
    public float Weight => 0;
    public int Value => BaseValue;
    public ItemCategory Category => ItemCategory.ValuableGold;

    public GoldPouch(Guid id, int amount)
    {
        Id = id;
        BaseValue = amount;
    }

    public void AlterCondition(int deltaCondition, EventBag eventBag)
    {

    }

    public void AlterQuality(int deltaCondition, EventBag eventBag)
    {

    }
}