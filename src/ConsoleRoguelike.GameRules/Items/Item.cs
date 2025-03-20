using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Items;

public interface Item : Entity
{
    public int BaseValue { get; }
    public int Value { get; }
    public ResourceI Condition { get; }
    public float Weight { get; }
}