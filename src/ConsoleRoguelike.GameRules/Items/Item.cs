using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Items;

public interface Item : Entity
{
    public ResourceI Condition { get; }
    public float Weight { get; }
}