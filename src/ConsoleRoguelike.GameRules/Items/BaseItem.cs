using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Items;

public class BaseItem : Item
{
    public int BaseValue { get; private set; }
    public Guid Id { get; private set; }
    public ResourceI Condition { get; private set; }
    public float Weight { get; private set; }
    public ResourceI Quality { get; private set; }
    public ItemCategory Category { get; }
    public BaseItem(Guid id,
                    ItemCategory category,
                    ResourceI condition, 
                    int quality, 
                    float weight, 
                    int baseValue)
    {   
        Id = id;
        Condition = condition ?? throw new ArgumentNullException(nameof(condition));
        Weight = weight;
        BaseValue = baseValue;
        Quality = new ResourceI(quality, 100);
        Category = category;
    }

    //TODO : Add Quality to the equation.
    public int Value => (int)(BaseValue * (0.5f + Condition.Ratio() / 2));

    public void AlterCondition(int deltaCondition, EventBag eventBag)
    {
        Condition.AlterCurrentValue(deltaCondition);
    }

    public void AlterQuality(int deltaQuality, EventBag eventBag)
    {
        Quality.AlterCurrentValue(deltaQuality);
    }
}