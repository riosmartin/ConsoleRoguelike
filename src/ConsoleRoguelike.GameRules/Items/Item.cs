using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Items;

public interface Item : Entity
{
    public int BaseValue { get; }
    public int Value { get; }
    public ResourceI Condition { get; }
    public int Quality { get; }
    public float Weight { get; }
    public ItemCategory Category { get; }
    public void AlterCondition(int deltaCondition, EventBag eventBag);
}