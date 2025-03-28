using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Items;

public interface Item : Entity
{
    public int BaseValue { get; }
    public int Value { get; }
    public ResourceI Condition { get; }
    public int Quality { get; }
    public float Weight { get; }

    public void AlterCondition(int deltaCondition);
}