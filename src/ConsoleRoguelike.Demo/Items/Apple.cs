using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items;

public class Apple : Item
{
    public Guid Id { get; private set; }
    public float Weight { get; private set; }
    public ResourceI Condition { get; private set; }

    public Apple()
    {
        Id = Guid.NewGuid();
        Weight = 0.1f;
        Condition = new ResourceI(75, 100);
    }
}