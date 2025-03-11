using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Items;

public class BaseItem : Item
{
    public Guid Id { get; private set; }
    public ResourceI Condition { get; private set; }
    public float Weight { get; private set; }

    public BaseItem(Guid id, ResourceI condition, float weight)
    {
        Id = id;
        Condition = condition ?? throw new ArgumentNullException(nameof(condition));
        Weight = weight;
    }
}