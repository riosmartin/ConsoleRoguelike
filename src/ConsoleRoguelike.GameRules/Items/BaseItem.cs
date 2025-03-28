using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Items;

public class BaseItem : Item
{
    public int BaseValue { get; private set; }
    public Guid Id { get; private set; }
    public ResourceI Condition { get; private set; }
    public float Weight { get; private set; }
    public int Quality { get; private set; }
    public BaseItem(Guid id, ResourceI condition, int quality, float weight, int baseValue)
    {   
        Id = id;
        Condition = condition ?? throw new ArgumentNullException(nameof(condition));
        Weight = weight;
        BaseValue = baseValue;
        Quality = quality;
    }

    public int Value => (int)(BaseValue * (0.5f + Condition.Ratio() / 2));

    public void AlterCondition(int deltaCondition, EventBag eventBag)
    {
        Condition.AlterCurrentValue(deltaCondition);
    }

    public void AlterCondition(int deltaCondition)
    {
        throw new NotImplementedException();
    }
}