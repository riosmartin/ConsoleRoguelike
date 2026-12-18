using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterGatheredResourceEvent : Event
{
    public Character Character { get; }
    public Item Resource { get; }
    public Item Tool { get; }
    public TileInhabitant Node { get; }
    public Point Target { get; }
    public bool Depleted { get; }
    public int RemainingCondition { get; }

    public CharacterGatheredResourceEvent(Character character, Item resource, Item tool, TileInhabitant node, Point target, bool depleted, int remainingCondition)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Resource = resource ?? throw new ArgumentNullException(nameof(resource));
        Tool = tool ?? throw new ArgumentNullException(nameof(tool));
        Node = node ?? throw new ArgumentNullException(nameof(node));
        Target = target;
        Depleted = depleted;
        RemainingCondition = remainingCondition;
    }
}
