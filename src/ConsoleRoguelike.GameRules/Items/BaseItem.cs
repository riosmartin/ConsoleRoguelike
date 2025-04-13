using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Items;

public class BaseItem : Item
{
    private readonly float _throwDamageMultiplier;
    public int BaseValue { get; private set; }
    public Guid Id { get; private set; }
    public ItemCondition Condition { get; private set; }
    public float Weight { get; private set; }
    public ItemQuality Quality { get; private set; }
    public ItemCategory Category { get; }
    public BaseItem(Guid id,
                    ItemCategory category,
                    ItemCondition condition,
                    ItemQuality quality, 
                    float weight, 
                    int baseValue,
                    float throwDamageMultiplier = 1f)
    {   
        Id = id;
        Condition = condition ?? throw new ArgumentNullException(nameof(condition));
        Weight = weight;
        BaseValue = baseValue;
        Quality = quality;
        Category = category;
        _throwDamageMultiplier = throwDamageMultiplier;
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

    public int GetThrowDistance(int throwingPower)
    {
        return (int)Math.Round((throwingPower - Weight * 100) * 10);
    }

    public int GetThrowDamage(int throwingPower)
    {
        return (int) (5 * Weight * _throwDamageMultiplier * (throwingPower / 100f));
    }

    public int GetThrowPrecision(int throwingPower, int distance)
    {
        throw new NotImplementedException();
    }

    public int GetThrowSpCost()
    {
        throw new NotImplementedException();
    }
}