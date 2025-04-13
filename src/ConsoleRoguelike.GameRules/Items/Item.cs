using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Items;

public interface Item : Entity
{
    public int BaseValue { get; }
    public int Value { get; }
    public ItemCondition Condition { get; }
    public ItemQuality Quality { get; }
    public float Weight { get; }
    public ItemCategory Category { get; }
    public void AlterCondition(int deltaCondition, EventBag eventBag);
    public void AlterQuality(int deltaQuality, EventBag eventBag);
    public int GetThrowDistance(int throwingPower);
    public int GetThrowDamage(int throwingPower);
    public int GetThrowPrecision(int throwingPower, int distance);
    public int GetThrowSpCost();
}